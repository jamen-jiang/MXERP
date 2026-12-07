using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Posts;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.Users;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 新增散镜订单跟踪命令(对应 Java AddRetailOrderTrackingCommand)
/// </summary>
public sealed class AddRetailOrderTrackingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderNumber">散镜订单号</param>
    /// <param name="retailOrderWorkStepId">散镜订单工序Id(可空)</param>
    /// <param name="employeeId">员工Id</param>
    /// <param name="reason">原因(可空)</param>
    public AddRetailOrderTrackingCommand(string retailOrderNumber, long? retailOrderWorkStepId, long employeeId, string? reason)
    {
        RetailOrderNumber = retailOrderNumber.Trim();
        RetailOrderWorkStepId = retailOrderWorkStepId;
        EmployeeId = employeeId;
        Reason = reason;
    }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string RetailOrderNumber { get; }

    /// <summary>
    /// 散镜订单工序Id(可空)
    /// </summary>
    public long? RetailOrderWorkStepId { get; }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; }

    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; }
}

/// <summary>
/// 新增散镜订单跟踪命令处理器
/// </summary>
public sealed class AddRetailOrderTrackingCommandHandler : ICommandHandler<AddRetailOrderTrackingCommand>
{
    private readonly IRetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPostRepository _postRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public AddRetailOrderTrackingCommandHandler(
        IRetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository,
        IUserRepository userRepository,
        IPostRepository postRepository,
        ICurrentUser currentUser)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
        _userRepository = userRepository;
        _postRepository = postRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理新增散镜订单跟踪命令
    /// </summary>
    public async Task HandleAsync(AddRetailOrderTrackingCommand command, CancellationToken cancellationToken = default)
    {
        long inDepartmentId = await GetCurrentDepartmentIdAsync(cancellationToken);
        try
        {
            RetailOrder model = await _retailOrderDomainService.AddTrackingAsync(
                command.RetailOrderNumber,
                command.RetailOrderWorkStepId,
                command.Reason,
                command.EmployeeId,
                inDepartmentId,
                _currentUser.GetId(),
                _currentUser.UserName ?? string.Empty,
                cancellationToken);
            await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
        catch (BusinessException ex)
        {
            throw new OperationFailedException(ex.Message);
        }
    }

    /// <summary>
    /// 取当前登录用户所属部门Id(取第一个岗位的部门)
    /// </summary>
    private async Task<long> GetCurrentDepartmentIdAsync(CancellationToken cancellationToken)
    {
        long userId = _currentUser.GetId();
        User user = await _userRepository.FindAsync(userId, cancellationToken)
            ?? throw new BusinessException($"用户{userId}不存在!");
        List<long> postIds = user.UserPosts.Where(x => !x.IsDeleted).Select(x => x.PostId).ToList();
        if (postIds.Count == 0)
        {
            throw new BusinessException($"用户{userId}未关联岗位,无法确定部门!");
        }

        Post? post = (await _postRepository.GetListByIdsAsync(postIds, cancellationToken)).FirstOrDefault();
        if (post is null)
        {
            throw new BusinessException($"用户{userId}未关联岗位,无法确定部门!");
        }

        return post.DepartmentId;
    }
}
