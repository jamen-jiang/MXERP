using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 按盘点单Id获取产品列表(对应 Java GetInventoryOrderSkuInfosQuery)
/// </summary>
public sealed class GetInventoryOrderSkuInfosQuery : IQuery<List<InventoryOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    public GetInventoryOrderSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按盘点单Id获取产品列表处理器
/// </summary>
[TransientService]
public sealed class GetInventoryOrderSkuInfosQueryHandler : IQueryHandler<GetInventoryOrderSkuInfosQuery, List<InventoryOrderItemDto>>
{
    private readonly IInventoryOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">盘点单查询服务</param>
    public GetInventoryOrderSkuInfosQueryHandler(IInventoryOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<InventoryOrderItemDto>> HandleAsync(GetInventoryOrderSkuInfosQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
