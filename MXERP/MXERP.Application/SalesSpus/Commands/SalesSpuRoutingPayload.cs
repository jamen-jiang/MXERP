namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 销售产品路线载荷(对应 Java SalesSpuRoutingPayload)
/// </summary>
public sealed class SalesSpuRoutingPayload
{
    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long? RoutingId { get; set; }
}
