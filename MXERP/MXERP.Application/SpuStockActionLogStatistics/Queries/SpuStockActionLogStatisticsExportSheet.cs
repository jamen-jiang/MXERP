using System.Data;
namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 出入库统计导出 sheet(sheet 名 = 仓库名)
/// </summary>
public sealed class SpuStockActionLogStatisticsExportSheet
{
    /// <summary>
    /// sheet 名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 数据表(表头取列名, Snow.Excel 直接写入)
    /// </summary>
    public DataTable Table { get; set; } = new();
}
