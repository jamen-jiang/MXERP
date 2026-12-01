using MXERP.Application.Common.Contracts;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 批量订单项销售Sku信息
/// </summary>
/// <remarks>
/// 对应 Java 侧 BulkOrderItemSalesSkuInfoResponse。
/// </remarks>
public sealed class BulkOrderItemSalesSkuInfoDto : SkuInfoDto
{
    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }
    /// <summary>
    /// 批量订单项Id(可空)
    /// </summary>
    public long? BulkOrderItemId { get; set; }
}
