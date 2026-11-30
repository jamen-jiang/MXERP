using MXERP.Application.Common.Contracts;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 出库单产品项响应: 对应 Java 侧 LeaveStockOrderItemResponse(extends SkuInfoResponse)
/// </summary>
public sealed class LeaveStockOrderItemDto : SkuInfoDto
{
    /// <summary>
    /// 出库单Id
    /// </summary>
    public long LeaveStockOrderId { get; set; }
}
