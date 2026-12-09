using Snow.Application.Dtos;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 成品出入库记录统计请求基类
/// </summary>
/// <remarks>
/// 对应 Java 侧 EndProductStockActionLogStatisticsRequest。
/// </remarks>
public class EndProductStockActionLogStatisticsRequest : PagedResultRequestDto
{
    /// <summary>
    /// 分类(Total / Inactive, 可空)
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// 成品代码列表(可空), 格式: SpuId_DegreesType
    /// </summary>
    public List<string> SpuCodes { get; set; } = [];

    /// <summary>
    /// 成品Id(即 SpuId, 可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 创建开始时间(可空)
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间(可空)
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 类型(可空, 钻取时取 Stock 表示库存口径)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 度数类型(可空)
    /// </summary>
    public string? DegreesType { get; set; }
}
