using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.InventoryOrders.Commands;

/// <summary>
/// 审核盘点单命令(对应 Java CheckInventoryOrderCommand)
/// </summary>
/// <remarks>
/// Java 的 Controller 没有用它(Check 接口发的是 FinishInventoryOrderCommand), 这里保留以对齐契约。
/// </remarks>
public sealed class CheckInventoryOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    public CheckInventoryOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 审核盘点单命令处理器
/// </summary>
[TransientService]
public sealed class CheckInventoryOrderCommandHandler : ICommandHandler<CheckInventoryOrderCommand>
{
    private readonly IInventoryOrderDomainService _domainService;
    private readonly IInventoryOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">盘点单领域服务</param>
    /// <param name="repository">盘点单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CheckInventoryOrderCommandHandler(
        IInventoryOrderDomainService domainService,
        IInventoryOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.InventoryOrder, "command.Id")]
    public async Task HandleAsync(CheckInventoryOrderCommand command, CancellationToken cancellationToken)
    {
        InventoryOrder model = await _domainService.CheckAsync(
            command.Id,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
