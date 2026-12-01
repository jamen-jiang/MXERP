namespace MXERP.Application.Stocks.Queries;

/// <summary>
/// 每日库存统计
/// </summary>
public sealed class EveryDayStockDto
{
    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 分组
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// 值
    /// </summary>
    public double? Value { get; set; }
}
