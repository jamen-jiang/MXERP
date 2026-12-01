namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 出入库统计导出 sheet(sheet 名 = 仓库名)
/// </summary>
public sealed class SpuStockActionLogStatisticsExportSheet
{
    /// <summary>
    /// sheet 名
    /// </summary>
    public string SheetName { get; set; } = string.Empty;

    /// <summary>
    /// 列顺序
    /// </summary>
    public List<string> Headers { get; set; } = [];

    /// <summary>
    /// 行数据(列名 -> 值)
    /// </summary>
    public List<Dictionary<string, object?>> Rows { get; set; } = [];
}
