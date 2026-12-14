using MXERP.Application.PurchaseBatches.Commands;
using MXERP.Application.PurchaseOrders.Commands;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 从采购批次生成采购单
/// </summary>
public sealed class GeneratePurchaseOrderFromPurchaseBatchesCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyId">公司Id</param>
    /// <param name="positionId">职位Id（可空）</param>
    /// <param name="deliveryOn">交货时间（可空）</param>
    /// <param name="deliveryer">收货人</param>
    /// <param name="deliveryerTelephone">收货电话</param>
    /// <param name="deliveryArea">收货地区</param>
    /// <param name="deliveryAddress">收货地址</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="items">采购批次明细</param>
    public GeneratePurchaseOrderFromPurchaseBatchesCommand(long companyId, long? positionId, DateTime? deliveryOn, string? deliveryer, string? deliveryerTelephone, string? deliveryArea, string? deliveryAddress, string? remark, List<GeneratePurchaseOrderFromBatchPayload> items)
    {
        CompanyId = companyId;
        PositionId = positionId;
        DeliveryOn = deliveryOn;
        Deliveryer = deliveryer;
        DeliveryerTelephone = deliveryerTelephone;
        DeliveryArea = deliveryArea;
        DeliveryAddress = deliveryAddress;
        Remark = remark;
        Items = items ?? [];
    }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; private set; }

    /// <summary>
    /// 职位Id（可空）
    /// </summary>
    public long? PositionId { get; private set; }

    /// <summary>
    /// 交货时间（可空）
    /// </summary>
    public DateTime? DeliveryOn { get; private set; }

    /// <summary>
    /// 收货人
    /// </summary>
    public string? Deliveryer { get; private set; }

    /// <summary>
    /// 收货电话
    /// </summary>
    public string? DeliveryerTelephone { get; private set; }

    /// <summary>
    /// 收货地区
    /// </summary>
    public string? DeliveryArea { get; private set; }

    /// <summary>
    /// 收货地址
    /// </summary>
    public string? DeliveryAddress { get; private set; }

    /// <summary>
    /// 备注（可空）
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 采购批次明细
    /// </summary>
    public List<GeneratePurchaseOrderFromBatchPayload> Items { get; private set; }
}

/// <summary>
/// 从采购批次生成采购单处理器
/// </summary>
[TransientService]
public sealed class GeneratePurchaseOrderFromPurchaseBatchesCommandHandler : ICommandHandler<GeneratePurchaseOrderFromPurchaseBatchesCommand>
{
    private readonly IPurchaseOrderDomainService _domainService;
    private readonly IPurchaseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">采购单领域服务</param>
    /// <param name="repository">采购单仓储</param>
    public GeneratePurchaseOrderFromPurchaseBatchesCommandHandler(IPurchaseOrderDomainService domainService, IPurchaseOrderRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(GeneratePurchaseOrderFromPurchaseBatchesCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Items.Count == 0)
        {
            throw new UserFriendlyException("请选择要生成采购单的采购批次");
        }

        List<GeneratePurchaseOrderFromBatchData> datas = command.Items
            .Select(x => new GeneratePurchaseOrderFromBatchData(x.PurchaseBatchId, x.SkuInfos.Select(s => new PurchaseOrderItemData(s.SkuId, s.WarehouseId, s.Qty, s.Price, s.TaxRate, s.Discount)).ToList()))
            .ToList();

        List<PurchaseOrder> models = await _domainService.GenerateFromBatchesAsync(
            command.CompanyId,
            command.PositionId,
            command.DeliveryOn,
            command.Deliveryer,
            command.DeliveryerTelephone,
            command.DeliveryArea,
            command.DeliveryAddress,
            command.Remark,
            datas,
            cancellationToken);

        foreach (PurchaseOrder model in models)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }
}
