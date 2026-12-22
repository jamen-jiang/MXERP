using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 修改申购单命令(对应 Java ModifyPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class ModifyPurchaseRequisitionOrderCommand : AddPurchaseRequisitionOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="purchaseRequisitionOrderItems">项列表</param>
    public ModifyPurchaseRequisitionOrderCommand(
        long id,
        long departmentId,
        string? remark,
        List<PurchaseRequisitionOrderItemPayload> purchaseRequisitionOrderItems
    )
        : base(departmentId, remark, purchaseRequisitionOrderItems)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改申购单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyPurchaseRequisitionOrderCommandHandler
    : ICommandHandler<ModifyPurchaseRequisitionOrderCommand, string>
{
    private readonly PurchaseRequisitionOrderDomainService _domainService;
    private readonly IPurchaseRequisitionOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">申购单领域服务</param>
    /// <param name="repository">申购单仓储</param>
    public ModifyPurchaseRequisitionOrderCommandHandler(
        PurchaseRequisitionOrderDomainService domainService,
        IPurchaseRequisitionOrderRepository repository
    )
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseRequisitionOrder, "command.Id")]
    public async Task<string> HandleAsync(
        ModifyPurchaseRequisitionOrderCommand command,
        CancellationToken cancellationToken
    )
    {
        PurchaseRequisitionOrder model = await _domainService.ModifyAsync(
            command.Id,
            command.DepartmentId,
            command.Remark,
            cancellationToken
        );

        List<PurchaseRequisitionOrderItemData> items = command
            .PurchaseRequisitionOrderItems.Select(x => new PurchaseRequisitionOrderItemData(
                x.SkuId,
                x.IsFirst,
                x.Qty,
                x.WeeklyUsage,
                x.CurrentQty,
                x.Purpose,
                x.MustDeliveryOn,
                x.DeliveryAddress,
                x.DeliveryOn,
                x.Remark
            ))
            .ToList();

        await _domainService.SyncPurchaseRequisitionOrderItemsAsync(
            model,
            items,
            cancellationToken
        );
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
