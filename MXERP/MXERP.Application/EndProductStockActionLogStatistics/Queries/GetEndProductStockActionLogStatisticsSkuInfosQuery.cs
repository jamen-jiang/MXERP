using MXERP.Application.Common.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 获取成品出入库记录统计 SKU 明细(钻取)
/// </summary>
public sealed class GetEndProductStockActionLogStatisticsSkuInfosQuery : IQuery<List<SkuInfoDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetEndProductStockActionLogStatisticsSkuInfosQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuId">成品Id(即 SpuId)</param>
    /// <param name="degreesType">度数类型</param>
    /// <param name="type">类型(Stock 表示库存口径)</param>
    /// <param name="finishedTimeStart">创建开始时间</param>
    /// <param name="finishedTimeEnd">创建结束时间</param>
    public GetEndProductStockActionLogStatisticsSkuInfosQuery(long? spuId, string? degreesType, string? type, DateTime? finishedTimeStart, DateTime? finishedTimeEnd)
    {
        SpuId = spuId;
        DegreesType = degreesType;
        Type = type;
        FinishedTimeStart = finishedTimeStart;
        FinishedTimeEnd = finishedTimeEnd;
    }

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
    /// 类型(可空, Stock 表示库存口径)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 度数类型(可空)
    /// </summary>
    public string? DegreesType { get; set; }
}

/// <summary>
/// 获取成品出入库记录统计 SKU 明细处理器
/// </summary>
[TransientService]
public sealed class GetEndProductStockActionLogStatisticsSkuInfosQueryHandler
    : IQueryHandler<GetEndProductStockActionLogStatisticsSkuInfosQuery, List<SkuInfoDto>>
{
    private readonly IEndProductStockActionLogStatisticsQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetEndProductStockActionLogStatisticsSkuInfosQueryHandler(IEndProductStockActionLogStatisticsQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<List<SkuInfoDto>> HandleAsync(
        GetEndProductStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        return _queryService.GetSkuInfosAsync(query, cancellationToken);
    }
}
