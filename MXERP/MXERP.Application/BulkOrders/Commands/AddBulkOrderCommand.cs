using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.SalesSpus;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 新增批量订单命令(对应 Java AddBulkOrderCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id。
/// </remarks>
public class AddBulkOrderCommand : ICommand<string>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AddBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="storeId">门店Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="bulkOrderItems">批量订单项列表(可空)</param>
    public AddBulkOrderCommand(string productType, long storeId, long companyId, string customerOrderNumber, string? customerPONumber, string? orderRef, string? customerSerialNumber, string? transportWay, DateTime? deliveryOn, string? remark, List<BulkOrderItemPayload>? bulkOrderItems)
    {
        ProductType = productType;
        StoreId = storeId;
        CompanyId = companyId;
        CustomerOrderNumber = customerOrderNumber;
        CustomerPONumber = customerPONumber;
        OrderRef = orderRef;
        CustomerSerialNumber = customerSerialNumber;
        TransportWay = transportWay;
        DeliveryOn = deliveryOn;
        Remark = remark;
        BulkOrderItems = bulkOrderItems ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }

    /// <summary>
    /// 运输方式(可空)
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 批量订单项列表
    /// </summary>
    public List<BulkOrderItemPayload> BulkOrderItems { get; set; } = [];
}

/// <summary>
/// 新增批量订单命令处理器
/// </summary>
public sealed class AddBulkOrderCommandHandler : ICommandHandler<AddBulkOrderCommand, string>
{
    private readonly IBulkOrderDomainService _bulkOrderDomainService;
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderDomainService">批量订单领域服务</param>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    public AddBulkOrderCommandHandler(IBulkOrderDomainService bulkOrderDomainService, IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderRepository bulkOrderRepository, IBulkOrderItemRepository bulkOrderItemRepository, ISalesSpuRepository salesSpuRepository)
    {
        _bulkOrderDomainService = bulkOrderDomainService;
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <inheritdoc />
    public async Task<string> HandleAsync(AddBulkOrderCommand command, CancellationToken cancellationToken)
    {
        double totalQty = command.BulkOrderItems.SelectMany(x => x.SkuInfos).Sum(x => x.Qty);

        BulkOrder model = await _bulkOrderDomainService.CreateAsync(
            command.ProductType,
            command.StoreId,
            command.CompanyId,
            command.CustomerOrderNumber,
            command.CustomerPONumber,
            command.OrderRef,
            command.CustomerSerialNumber,
            command.TransportWay,
            command.DeliveryOn,
            totalQty,
            command.Remark,
            cancellationToken);

        await _bulkOrderRepository.InsertAsync(model, autoSave: true, cancellationToken);

        foreach (BulkOrderItemPayload itemPayload in command.BulkOrderItems)
        {
            SalesSpu salesSpu = await _salesSpuRepository.GetWithDetailsAsync(itemPayload.SalesSpuId, cancellationToken)
                ?? throw new UserFriendlyException("销售产品" + itemPayload.SalesSpuId + "不存在!");

            SalesSpuAssignItem assignItem = salesSpu.GetDefaultAssignItem();

            BulkOrderItem item = await _bulkOrderItemDomainService.CreateAsync(
                model.Id,
                salesSpu.Id,
                salesSpu.Code,
                itemPayload.CustomerSpuId,
                itemPayload.CustomerSpuCode,
                assignItem.SpuId,
                assignItem.WarehouseId,
                itemPayload.PacketInfo,
                itemPayload.Remark,
                itemPayload.AttachmentIds,
                itemPayload.Attachments,
                cancellationToken);

            ValidateEndProductSize(salesSpu, itemPayload);

            await _bulkOrderItemDomainService.SyncSalesSkusAsync(item, itemPayload.ToSalesSkuData(), cancellationToken);
            await _bulkOrderItemRepository.InsertAsync(item, autoSave: true, cancellationToken);
        }

        return model.Number;
    }

    /// <summary>
    /// 成品校验镜大是否存在(对应 Java 的 otherAttributes["Size"] 校验)
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="itemPayload">批量订单项</param>
    internal static void ValidateEndProductSize(SalesSpu salesSpu, BulkOrderItemPayload itemPayload)
    {
        if (salesSpu.ProductType != nameof(ProductTypeEnum.EndProduct))
        {
            return;
        }

        foreach (BulkOrderItemSalesSkuPayload skuInfo in itemPayload.SkuInfos)
        {
            bool hasSize = skuInfo.OtherAttributes is not null
                && skuInfo.OtherAttributes.TryGetValue("Size", out object? size)
                && size is not null
                && !string.IsNullOrEmpty(size.ToString());

            if (!hasSize)
            {
                throw new UserFriendlyException("销售产品" + salesSpu.Code + ":" + SkuAttributeUtils.ToText(skuInfo.SkuAttributes?.ToValueObject()) + " 镜大不存在!");
            }
        }
    }
}
