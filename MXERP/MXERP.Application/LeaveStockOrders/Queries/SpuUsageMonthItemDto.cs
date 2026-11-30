using MXERP.Application.Common.Contracts;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 产品月度用量项: 对应 Java 侧 SpuUsageMonthItem
/// </summary>
public sealed class SpuUsageMonthItemDto
{
    /// <summary>
    /// 月份(可空)
    /// </summary>
    public int? Month { get; set; }

    /// <summary>
    /// Sku 信息
    /// </summary>
    public SkuInfoDto SkuInfo { get; set; } = new();
}
