using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 按入库单Id获取产品列表(对应 Java GetEnterStockOrderSkuInfosQuery)
/// </summary>
public sealed class GetEnterStockOrderSkuInfosQuery : IQuery<List<EnterStockOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">入库单Id</param>
    public GetEnterStockOrderSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 入库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按入库单Id获取产品列表处理器
/// </summary>
[TransientService]
public sealed class GetEnterStockOrderSkuInfosQueryHandler : IQueryHandler<GetEnterStockOrderSkuInfosQuery, List<EnterStockOrderItemDto>>
{
    private readonly IEnterStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">入库单查询服务</param>
    public GetEnterStockOrderSkuInfosQueryHandler(IEnterStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<EnterStockOrderItemDto>> HandleAsync(GetEnterStockOrderSkuInfosQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
