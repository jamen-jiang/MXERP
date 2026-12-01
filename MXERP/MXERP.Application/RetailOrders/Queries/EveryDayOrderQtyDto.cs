namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 每日来单量响应(对应 Java EveryDayOrderQtyResponse)
/// </summary>
public sealed class EveryDayOrderQtyDto
{
    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 组别编码(可空)
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// 公司Id(可空)
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Value { get; set; }
}
