using MXERP.Application.Security;
using MXERP.Domain.ExternalRetailOrderTrackings;
using MXERP.Domain.Users;
using Snow.Messaging;
using Snow.Users;
using Snow.Exceptions;

namespace MXERP.Application.ExternalRetailOrderTrackings.Commands;

/// <summary>
/// 添加外部散镜订单跟踪命令
/// </summary>
public sealed class AddExternalRetailOrderTrackingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="externalRetailOrderNumber">外部散镜订单号</param>
    /// <param name="externalRetailOrderWorkStepId">工序Id(可空)</param>
    /// <param name="reason">原因(可空)</param>
    /// <param name="employeeId">员工Id</param>
    public AddExternalRetailOrderTrackingCommand(string externalRetailOrderNumber, long? externalRetailOrderWorkStepId, string? reason, long employeeId)
    {
        ExternalRetailOrderNumber = (externalRetailOrderNumber ?? string.Empty).Trim();
        ExternalRetailOrderWorkStepId = externalRetailOrderWorkStepId;
        Reason = reason;
        EmployeeId = employeeId;
    }

    /// <summary>
    /// 外部散镜订单号
    /// </summary>
    public string ExternalRetailOrderNumber { get; }

    /// <summary>
    /// 工序Id(可空)
    /// </summary>
    public long? ExternalRetailOrderWorkStepId { get; }

    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; }
}

/// <summary>
/// 添加外部散镜订单跟踪命令处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 AddExternalRetailOrderTrackingCommandHandler: 入部门取当前用户关联的第一个部门,
/// 领域服务返回 null(工序与原因都没提供)时什么也不做。
/// </remarks>
public sealed class AddExternalRetailOrderTrackingCommandHandler : ICommandHandler<AddExternalRetailOrderTrackingCommand>
{
    private readonly IExternalRetailOrderTrackingDomainService _domainService;
    private readonly IExternalRetailOrderTrackingRepository _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IUserPermissionLoader _permissionLoader;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">领域服务</param>
    /// <param name="repository">仓储</param>
    /// <param name="currentUser">当前用户</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="permissionLoader">用户权限加载器</param>
    public AddExternalRetailOrderTrackingCommandHandler(IExternalRetailOrderTrackingDomainService domainService, IExternalRetailOrderTrackingRepository repository, ICurrentUser currentUser, IUserRepository userRepository, IUserPermissionLoader permissionLoader)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
        _userRepository = userRepository;
        _permissionLoader = permissionLoader;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddExternalRetailOrderTrackingCommand command, CancellationToken cancellationToken = default)
    {
        // Java 用 currentUser.getDepartmentIds(), Snow 的 ICurrentUser 不带部门, 只能经权限加载器取
        long userId = _currentUser.GetId();
        User? user = await _userRepository.GetWithDetailsAsync(userId, cancellationToken);
        UserPermissionData permission = user is null
            ? throw new BusinessException("外部散镜订单" + command.ExternalRetailOrderNumber + "当前用户关联的部门不存在!")
            : await _permissionLoader.LoadAsync(user, cancellationToken);

        long inDepartmentId = permission.DepartmentIds.FirstOrDefault();
        if (inDepartmentId == 0)
        {
            throw new BusinessException("外部散镜订单" + command.ExternalRetailOrderNumber + "当前用户关联的部门不存在!");
        }

        try
        {
            ExternalRetailOrderTracking? tracking = await _domainService.AddTrackingAsync(
                command.ExternalRetailOrderNumber,
                command.ExternalRetailOrderWorkStepId,
                command.Reason,
                command.EmployeeId,
                inDepartmentId,
                cancellationToken);

            if (tracking is null)
            {
                return;
            }

            await _repository.InsertAsync(tracking, autoSave: true, cancellationToken);
        }
        catch (BusinessException ex)
        {
            throw new OperationFailedException(ex.Message);
        }
    }
}
