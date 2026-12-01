using System.Text.Json.Serialization;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 出入库统计行
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogStatisticsResponse。
/// opening / ending 是"当前库存 + 时间点之后的净变化", 按 Java 语义取整为 int。
/// </remarks>
public class SpuStockActionLogStatisticsDto
{
    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string? SpuName { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商旧代码
    /// </summary>
    public string? SupplierOldCode { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 期初库存
    /// </summary>
    public int Opening { get; set; }

    /// <summary>
    /// 期末库存
    /// </summary>
    public int Ending { get; set; }

    /// <summary>
    /// 动态列: 入库业务类型 / 客户代码 / 出库业务类型 的字典值 -> 数量
    /// </summary>
    [JsonConverter(typeof(RawKeyIntDictionaryConverter))]
    public Dictionary<string, int> Dynamics { get; set; } = [];
}
