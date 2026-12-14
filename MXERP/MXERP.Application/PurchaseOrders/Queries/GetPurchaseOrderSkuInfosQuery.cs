using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 按采购单Id查询产品项: 对应 Java 侧 GetPurchaseOrderSkuInfosQuery
/// </summary>
public sealed class GetPurchaseOrderSkuInfosQuery : IQuery<List<PurchaseOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    public GetPurchaseOrderSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按采购单Id查询产品项处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseOrderSkuInfosQueryHandler : IQueryHandler<GetPurchaseOrderSkuInfosQuery, List<PurchaseOrderItemDto>>
{
    private readonly IPurchaseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购单查询服务</param>
    public GetPurchaseOrderSkuInfosQueryHandler(IPurchaseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PurchaseOrderItemDto>> HandleAsync(GetPurchaseOrderSkuInfosQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
