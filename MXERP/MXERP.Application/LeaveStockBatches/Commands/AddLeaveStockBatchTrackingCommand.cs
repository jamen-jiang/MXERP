using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.Posts;
using MXERP.Domain.Users;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockBatches.Commands;

/// <summary>
/// 添加出库批次跟踪命令
/// </summary>
public sealed class AddLeaveStockBatchTrackingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchNumber">出库批次号</param>
    /// <param name="workStepId">工序Id(可空)</param>
    /// <param name="employeeId">员工Id</param>
    /// <param name="reason">原因(可空)</param>
    public AddLeaveStockBatchTrackingCommand(string leaveStockBatchNumber, long? workStepId, long employeeId, string? reason)
    {
        LeaveStockBatchNumber = leaveStockBatchNumber;
        WorkStepId = workStepId;
        EmployeeId = employeeId;
        Reason = reason;
    }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string LeaveStockBatchNumber { get; private set; }

    /// <summary>
    /// 工序Id(可空)
    /// </summary>
    public long? WorkStepId { get; private set; }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; private set; }

    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; private set; }
}

/// <summary>
/// 添加出库批次跟踪命令处理器
/// </summary>
public sealed class AddLeaveStockBatchTrackingCommandHandler : ICommandHandler<AddLeaveStockBatchTrackingCommand>
{
    private readonly ILeaveStockBatchDomainService _leaveStockBatchDomainService;
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPostRepository _postRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchDomainService">出库批次领域服务</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="postRepository">岗位仓储</param>
    /// <param name="currentUser">当前用户</param>
    public AddLeaveStockBatchTrackingCommandHandler(ILeaveStockBatchDomainService leaveStockBatchDomainService, ILeaveStockBatchRepository leaveStockBatchRepository, IUserRepository userRepository, IPostRepository postRepository, ICurrentUser currentUser)
    {
        _leaveStockBatchDomainService = leaveStockBatchDomainService;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _userRepository = userRepository;
        _postRepository = postRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddLeaveStockBatchTrackingCommand command, CancellationToken cancellationToken)
    {
        long departmentId = await GetCurrentDepartmentIdAsync(cancellationToken);
        try
        {
            LeaveStockBatch model = await _leaveStockBatchDomainService.AddTrackingAsync(command.LeaveStockBatchNumber, command.WorkStepId, command.Reason, command.EmployeeId, departmentId, cancellationToken);
            await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
        catch (BusinessException ex)
        {
            throw new OperationFailedException(ex.Message);
        }
    }

    /// <summary>
    /// 取当前用户第一个岗位所属部门Id
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>部门Id</returns>
    private async Task<long> GetCurrentDepartmentIdAsync(CancellationToken cancellationToken)
    {
        long userId = _currentUser.GetId();
        User? user = await _userRepository.FindAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new BusinessException($"用户{userId}不存在!");
        }

        List<long> postIds = user.UserPosts.Where(x => !x.IsDeleted).Select(x => x.PostId).ToList();
        if (postIds.Count == 0)
        {
            throw new BusinessException($"用户{userId}未关联岗位,无法确定部门!");
        }

        List<Post> posts = await _postRepository.GetListByIdsAsync(postIds, cancellationToken);
        Post? post = posts.FirstOrDefault();
        if (post is null)
        {
            throw new BusinessException($"用户{userId}未关联岗位,无法确定部门!");
        }

        return post.DepartmentId;
    }
}
