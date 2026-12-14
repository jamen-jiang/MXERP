using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 分页查询出入库统计
/// </summary>
public sealed class GetPageSpuStockActionLogStatisticsQuery
    : SpuStockActionLogStatisticsRequest, IQuery<PagedResultDto<SpuStockActionLogStatisticsDto>>
{
}

/// <summary>
/// 分页查询出入库统计处理器
/// </summary>
[TransientService]
public sealed class GetPageSpuStockActionLogStatisticsQueryHandler
    : IQueryHandler<GetPageSpuStockActionLogStatisticsQuery, PagedResultDto<SpuStockActionLogStatisticsDto>>
{
    private readonly ISpuStockActionLogStatisticsQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetPageSpuStockActionLogStatisticsQueryHandler(ISpuStockActionLogStatisticsQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<PagedResultDto<SpuStockActionLogStatisticsDto>> HandleAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
