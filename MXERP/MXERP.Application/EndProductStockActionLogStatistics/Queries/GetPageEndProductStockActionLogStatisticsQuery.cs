using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 分页查询成品出入库记录统计
/// </summary>
public sealed class GetPageEndProductStockActionLogStatisticsQuery
    : EndProductStockActionLogStatisticsRequest, IQuery<PagedResultDto<EndProductStockActionLogStatisticsDto>>
{
}

/// <summary>
/// 分页查询成品出入库记录统计处理器
/// </summary>
[TransientService]
public sealed class GetPageEndProductStockActionLogStatisticsQueryHandler
    : IQueryHandler<GetPageEndProductStockActionLogStatisticsQuery, PagedResultDto<EndProductStockActionLogStatisticsDto>>
{
    private readonly IEndProductStockActionLogStatisticsQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetPageEndProductStockActionLogStatisticsQueryHandler(IEndProductStockActionLogStatisticsQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<PagedResultDto<EndProductStockActionLogStatisticsDto>> HandleAsync(
        GetPageEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
