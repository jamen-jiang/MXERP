using Snow.Application.Dtos;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 出入库统计查询条件
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogStatisticsRequest(extends PageRequestWithUnique)。
/// UniqueValues 的元素形如 "spuId|warehouseId", 只被导出明细使用。
/// </remarks>
public class SpuStockActionLogStatisticsRequest : PagedResultRequestDto
{
    /// <summary>
    /// 产品类型(必填)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 类型(可空, Opening / Ending / 业务类型 / 客户代码)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 开始时间(可空)
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 结束时间(可空)
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 唯一值过滤(可空), 元素形如 "spuId|warehouseId"
    /// </summary>
    public List<string>? UniqueValues { get; set; }
}
