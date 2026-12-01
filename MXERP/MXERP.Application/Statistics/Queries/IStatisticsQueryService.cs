using MXERP.Application.RetailOrders.Queries;

namespace MXERP.Application.Statistics.Queries;

/// <summary>
/// 统计分析查询服务
/// </summary>
public interface IStatisticsQueryService
{
    /// <summary>
    /// 获取批发订单每日来单量
    /// </summary>
    Task<List<EveryDayOrderQtyDto>> GetBulkOrderEveryDayQtyAsync(CancellationToken cancellationToken = default);
}
