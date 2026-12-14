using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Commands;

/// <summary>
/// 完成盘点单命令(对应 Java FinishInventoryOrderCommand)
/// </summary>
public sealed class FinishInventoryOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    public FinishInventoryOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 完成盘点单命令处理器
/// </summary>
/// <remarks>
/// 与 Java 侧一致: 方法体被注释掉, 是空操作。
/// Java 的 InventoryOrderController.Check 发的正是本命令, 所以审核入口实际不落任何数据变更。
/// </remarks>
[TransientService]
public sealed class FinishInventoryOrderCommandHandler : ICommandHandler<FinishInventoryOrderCommand>
{
    /// <inheritdoc />
    [DistributedLock(EntityConst.InventoryOrder, "command.Id")]
    public Task HandleAsync(FinishInventoryOrderCommand command, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
