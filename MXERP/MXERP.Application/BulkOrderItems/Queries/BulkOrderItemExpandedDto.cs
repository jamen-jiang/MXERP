using MXERP.Application.BulkOrders.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 批量订单项视图响应(对应 Java BulkOrderItemExpandedDto): 订单项 + 所属批量订单上下文
/// </summary>
public sealed class BulkOrderItemExpandedDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 是否已分配(可空)
    /// </summary>
    public bool? IsAssign { get; set; }

    /// <summary>
    /// 是否已确认
    /// </summary>
    public bool IsConfirm { get; set; }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }

    /// <summary>
    /// 批量订单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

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
    /// 门店Id
    /// </summary>
    public long StoreId { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式(可空)
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string SalesSpuName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 品牌Id(可空)
    /// </summary>
    public long? BrandId { get; set; }

    /// <summary>
    /// 品牌代码(可空)
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称(可空)
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 抽仓数量
    /// </summary>
    public double DeductQty { get; set; }

    /// <summary>
    /// 订购数量
    /// </summary>
    public double CustomizedQty { get; set; }

    /// <summary>
    /// 已出库数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 待出库数量
    /// </summary>
    public double PendingLeaveStockQty { get; set; }

    /// <summary>
    /// 欠数: 数量 - 已出库数量
    /// </summary>
    public double OweQty
    {
        get { return Qty - LeaveStockQty; }
    }

    /// <summary>
    /// 包装信息(可空)
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 订单备注(可空)
    /// </summary>
    public string? BulkOrderRemark { get; set; }

    /// <summary>
    /// 附件Id列表(可空)
    /// </summary>
    public List<long>? AttachmentIds { get; set; }

    /// <summary>
    /// 销售Sku信息列表
    /// </summary>
    public List<BulkOrderItemSalesSkuInfoDto> SkuInfos { get; set; } = [];
}
