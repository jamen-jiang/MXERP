namespace MXERP.Application.Abstractions.Integration.HkoTracking;

/// <summary>
/// BOM 单批量请求包裹体(对应 Java 侧 <c>BomOrderBatchRequest</c>)
/// </summary>
public sealed class BomOrderBatchRequest
{
    /// <summary>
    /// BOM 单集合
    /// </summary>
    public List<BomOrderRequest> BomOrders { get; set; } = [];
}
