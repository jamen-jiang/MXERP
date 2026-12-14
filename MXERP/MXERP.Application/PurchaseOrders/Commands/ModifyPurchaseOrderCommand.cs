using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 修改采购单命令: 对应 Java 侧 ModifyPurchaseOrderCommand(extends AddPurchaseOrderCommand)
/// </summary>
public sealed class ModifyPurchaseOrderCommand : AddPurchaseOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="positionId">仓位Id(可空)</param>
    /// <param name="supplierId">供应商Id</param>
    /// <param name="payMode">支付方式(可空)</param>
    /// <param name="deliveryMode">送货方式(可空)</param>
    /// <param name="deliveryOn">收货时间(可空)</param>
    /// <param name="deliveryer">收货人</param>
    /// <param name="deliveryerTelephone">收货人电话</param>
    /// <param name="deliveryArea">收货地区</param>
    /// <param name="deliveryAddress">收货地址</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">产品项列表</param>
    public ModifyPurchaseOrderCommand(
        long id,
        string productType,
        long companyId,
        long? positionId,
        long supplierId,
        string? payMode,
        string? deliveryMode,
        DateTime? deliveryOn,
        string deliveryer,
        string deliveryerTelephone,
        string deliveryArea,
        string deliveryAddress,
        string? remark,
        List<PurchaseOrderItemPayload> skuInfos)
        : base(productType, companyId, positionId, supplierId, payMode, deliveryMode, deliveryOn, deliveryer, deliveryerTelephone, deliveryArea, deliveryAddress, remark, skuInfos)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改采购单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyPurchaseOrderCommandHandler : ICommandHandler<ModifyPurchaseOrderCommand, long>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IPurchaseOrderDomainService _domainService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">采购单仓储</param>
    /// <param name="domainService">采购单领域服务</param>
    public ModifyPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IPurchaseOrderDomainService domainService)
    {
        _repository = repository;
        _domainService = domainService;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseOrder, "command.Id")]
    public async Task<long> HandleAsync(ModifyPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        PurchaseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"采购单:{command.Id}不存在!");

        model.Modify(
            command.CompanyId,
            command.PositionId,
            command.PayMode,
            command.DeliveryOn,
            command.Deliveryer,
            command.DeliveryerTelephone,
            command.DeliveryArea,
            command.DeliveryAddress,
            command.Remark);

        List<PurchaseOrderItemData> skuInfos = command.SkuInfos
            .Select(x => new PurchaseOrderItemData(x.SkuId, x.WarehouseId, x.Qty, x.Price, x.TaxRate, x.Discount))
            .ToList();

        await _domainService.ModifyItemsAsync(model, skuInfos, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
