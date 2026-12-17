using MXERP.Application.Security;
using MXERP.Common.Responses;
using MXERP.Domain.Employees;
using MXERP.Domain.ExternalLeaveStockOrders;
using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.ExternalLeaveStockOrders.Commands;

/// <summary>
/// 添加外部出库单跟踪命令(对应 Java AddExternalLeaveStockOrderTrackingCommand)
/// </summary>
public sealed class AddExternalLeaveStockOrderTrackingCommand : ICommand
{

    public AddExternalLeaveStockOrderTrackingCommand(
        string externalLeaveStockOrderNumber,
        long? workStepId,
        long employeeId,
        string? reason
    )
    {
        ExternalLeaveStockOrderNumber = externalLeaveStockOrderNumber;
        WorkStepId = workStepId;
        EmployeeId = employeeId;
        Reason = reason;
    }

    public AddExternalLeaveStockOrderTrackingCommand(

    )
    {

    }
    /// <summary>
    /// 构造器
    /// </summary>
    /// <summary>
    /// 外部出库单号
    /// </summary>
    public string ExternalLeaveStockOrderNumber { get; private set; } = string.Empty;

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
/// 添加外部出库单跟踪命令处理器
/// </summary>
/// <remarks>
/// 入部门取当前用户关联的第一个部门; 领域异常直接冒泡。
/// </remarks>
[TransientService]
public sealed class AddExternalLeaveStockOrderTrackingCommandHandler : ICommandHandler<AddExternalLeaveStockOrderTrackingCommand>
{
    private readonly ExternalLeaveStockOrderDomainService _domainService;
    private readonly IExternalLeaveStockOrderRepository _repository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IUserPermissionLoader _permissionLoader;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">外部出库单领域服务</param>
    /// <param name="repository">外部出库单仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="currentUser">当前用户</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="permissionLoader">用户权限加载器</param>
    public AddExternalLeaveStockOrderTrackingCommandHandler(
        ExternalLeaveStockOrderDomainService domainService,
        IExternalLeaveStockOrderRepository repository,
        IEmployeeRepository employeeRepository,
        ICurrentUser currentUser,
        IUserRepository userRepository,
        IUserPermissionLoader permissionLoader)
    {
        _domainService = domainService;
        _repository = repository;
        _employeeRepository = employeeRepository;
        _currentUser = currentUser;
        _userRepository = userRepository;
        _permissionLoader = permissionLoader;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddExternalLeaveStockOrderTrackingCommand command, CancellationToken cancellationToken = default)
    {
        Employee employee = await _employeeRepository.FindAsync(command.EmployeeId, cancellationToken)
            ?? throw new UserFriendlyException($"员工{command.EmployeeId}不存在!");

        // Java 用 currentUser.getDepartmentIds(), Snow 的 ICurrentUser 不带部门, 只能经权限加载器取
        long userId = _currentUser.GetId();
        User? user = await _userRepository.GetWithDetailsAsync(userId, cancellationToken);
        UserPermissionData permission = user is null
            ? throw new UserFriendlyException($"外部出库单{command.ExternalLeaveStockOrderNumber}当前用户关联的部门不存在!")
            : await _permissionLoader.LoadAsync(user, cancellationToken);

        long inDepartmentId = permission.DepartmentIds.FirstOrDefault();
        if (inDepartmentId == 0)
        {
            throw new UserFriendlyException($"外部出库单{command.ExternalLeaveStockOrderNumber}当前用户关联的部门不存在!");
        }

        ExternalLeaveStockOrder model = await _domainService.AddTrackingAsync(
            command.ExternalLeaveStockOrderNumber,
            command.WorkStepId,
            command.Reason,
            employee.Id,
            employee.DepartmentId,
            inDepartmentId,
            userId,
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
