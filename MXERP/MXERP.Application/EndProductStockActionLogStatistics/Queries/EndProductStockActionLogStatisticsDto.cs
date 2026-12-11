using System.Data;
using System.Text.Json.Serialization;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 成品出入库记录统计响应
/// </summary>
public sealed class EndProductStockActionLogStatisticsDto
{
    /// <summary>
    /// 成品Id(即 SpuId)
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 供应商代码(可空)
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 成品代码(即 Spu 代码, 已加 +/- 后缀)
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品名称(即 Spu 名称, 已加 +/- 后缀)
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 度数类型(+/- 正散 / -/- 负散)
    /// </summary>
    public string DegreesType { get; set; } = string.Empty;

    /// <summary>
    /// 库存 = 当前库存 + 结束时间之后的净变化
    /// </summary>
    public double Stock { get; set; }

    /// <summary>
    /// 动态列: 业务类型(字典值) -> 数量
    /// </summary>
    [JsonConverter(typeof(RawKeyDictionaryConverter))]
    public Dictionary<string, double> Dynamics { get; set; } = [];
}

/// <summary>
/// 成品出入库记录统计导出 sheet
/// </summary>
/// <remarks>
/// 表头取自 DataTable 的列名, 直接交给 Snow.Excel 写入。
/// </remarks>
public sealed class EndProductStockActionLogStatisticsExportSheet
{
    /// <summary>
    /// 分类(Total / Inactive), 同时作为 sheet 名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 数据表(表头取列名, Snow.Excel 直接写入)
    /// </summary>
    public DataTable Table { get; set; } = new();
}
