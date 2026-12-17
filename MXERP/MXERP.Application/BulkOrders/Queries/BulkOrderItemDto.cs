using Snow.Application.Dtos;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 批量订单项
/// </summary>
/// <remarks>
/// 对应 Java 侧 BulkOrderItemDto。
/// </remarks>
public sealed class BulkOrderItemDto : EntityDto
{
    /// <summary>
    /// 是否已分配(可空)
    /// </summary>
    public bool IsAssign { get; set; }

    /// <summary>
    /// 是否已确认
    /// </summary>
    public bool IsConfirm { get; set; }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }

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
    /// Sku信息列表
    /// </summary>
    public List<BulkOrderItemSalesSkuInfoDto> SkuInfos { get; set; } = [];

    /// <summary>
    /// 附件Id列表
    /// </summary>
    public List<long> AttachmentIds { get; set; } = [];
}
