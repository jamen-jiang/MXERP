using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.InventoryOrders.Commands;

/// <summary>
/// 取消盘点单命令(对应 Java CancelInventoryOrderCommand)
/// </summary>
public sealed class CancelInventoryOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelInventoryOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 取消盘点单命令处理器
/// </summary>
[TransientService]
public sealed class CancelInventoryOrderCommandHandler : ICommandHandler<CancelInventoryOrderCommand>
{
    private readonly IInventoryOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">盘点单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelInventoryOrderCommandHandler(IInventoryOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.InventoryOrder, "command.Id")]
    public async Task HandleAsync(CancelInventoryOrderCommand command, CancellationToken cancellationToken)
    {
        InventoryOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"盘点单:{command.Id}不存在!");

        model.Cancel(_currentUser.GetId(), _currentUser.UserName ?? string.Empty, command.Remark);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
