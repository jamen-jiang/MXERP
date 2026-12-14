using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 按出库单Id获取产品列表(对应 Java GetLeaveStockOrderSkuInfosQuery)
/// </summary>
public sealed class GetLeaveStockOrderSkuInfosQuery : IQuery<List<LeaveStockOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库单Id</param>
    public GetLeaveStockOrderSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按出库单Id获取产品列表处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockOrderSkuInfosQueryHandler : IQueryHandler<GetLeaveStockOrderSkuInfosQuery, List<LeaveStockOrderItemDto>>
{
    private readonly ILeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    public GetLeaveStockOrderSkuInfosQueryHandler(ILeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockOrderItemDto>> HandleAsync(GetLeaveStockOrderSkuInfosQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
