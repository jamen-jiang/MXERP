using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 弃审采购单命令: 对应 Java 侧 UnCheckPurchaseOrderCommand
/// </summary>
public sealed class UnCheckPurchaseOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    /// <param name="remark">备注(可空)</param>
    public UnCheckPurchaseOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 弃审采购单命令处理器
/// </summary>
[TransientService]
public sealed class UnCheckPurchaseOrderCommandHandler : ICommandHandler<UnCheckPurchaseOrderCommand>
{
    private readonly IPurchaseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">采购单仓储</param>
    public UnCheckPurchaseOrderCommandHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseOrder, "command.Id")]
    public async Task HandleAsync(UnCheckPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        PurchaseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"采购单:{command.Id}不存在!");

        model.UnCheck(command.Remark);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
