using MXERP.Application.Common.Contracts;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 批量订单项
/// </summary>
/// <remarks>
/// 对应 Java 侧 BulkOrderItemResponse。
/// </remarks>
public sealed class BulkOrderItemDto : SkuInfoDto
{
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
