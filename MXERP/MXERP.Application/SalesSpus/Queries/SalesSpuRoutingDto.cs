namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品路线响应(对应 Java SalesSpuRoutingResponse)
/// </summary>
public sealed class SalesSpuRoutingDto
{
    /// <summary>
    /// 销售产品路线Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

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
    /// 路线Id
    /// </summary>
    public long RoutingId { get; set; }

    /// <summary>
    /// 路线代码
    /// </summary>
    public string RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 路线名称
    /// </summary>
    public string RoutingName { get; set; } = string.Empty;
}
