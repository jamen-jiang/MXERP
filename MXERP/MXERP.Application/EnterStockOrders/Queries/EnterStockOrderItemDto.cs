using MXERP.Application.Common.Contracts;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 入库单产品项响应: 对应 Java 侧 EnterStockOrderItemResponse(extends SkuInfoResponse)
/// </summary>
public sealed class EnterStockOrderItemDto : SkuInfoDto
{
    /// <summary>
    /// 入库单Id
    /// </summary>
    public long EnterStockOrderId { get; set; }

}
