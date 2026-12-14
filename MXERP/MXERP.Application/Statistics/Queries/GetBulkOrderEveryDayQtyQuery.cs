using MXERP.Application.RetailOrders.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Statistics.Queries;

/// <summary>
/// 获取批发订单每日来单量
/// </summary>
public sealed class GetBulkOrderEveryDayQtyQuery : IQuery<List<EveryDayOrderQtyDto>>
{
}

/// <summary>
/// 获取批发订单每日来单量处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderEveryDayQtyQueryHandler : IQueryHandler<GetBulkOrderEveryDayQtyQuery, List<EveryDayOrderQtyDto>>
{
    private readonly IStatisticsQueryService _statisticsQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="statisticsQueryService">统计分析查询服务</param>
    public GetBulkOrderEveryDayQtyQueryHandler(IStatisticsQueryService statisticsQueryService)
    {
        _statisticsQueryService = statisticsQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task<List<EveryDayOrderQtyDto>> HandleAsync(GetBulkOrderEveryDayQtyQuery query, CancellationToken cancellationToken = default)
    {
        return _statisticsQueryService.GetBulkOrderEveryDayQtyAsync(cancellationToken);
    }
}
