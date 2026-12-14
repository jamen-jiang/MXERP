using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 完成采购单命令: 对应 Java 侧 FinishPurchaseOrderCommand
/// </summary>
public sealed class FinishPurchaseOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    public FinishPurchaseOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 完成采购单命令处理器: 与 Java 一致, Java 侧 handle 方法体整段被注释, 此处保持空操作
/// </summary>
[TransientService]
public sealed class FinishPurchaseOrderCommandHandler : ICommandHandler<FinishPurchaseOrderCommand>
{
    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseOrder, "command.Id")]
    public Task HandleAsync(FinishPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
