using MXERP.Application.BulkOrders.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 按订单项Id查询销售Sku列表(对应 Java GetBulkOrderItemSalesSkusByIdQuery)
/// </summary>
public sealed class GetBulkOrderItemSalesSkusByIdQuery : IQuery<List<BulkOrderItemSalesSkuInfoDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemSalesSkusByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public GetBulkOrderItemSalesSkusByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按订单项Id查询销售Sku列表处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemSalesSkusByIdQueryHandler : IQueryHandler<GetBulkOrderItemSalesSkusByIdQuery, List<BulkOrderItemSalesSkuInfoDto>>
{
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    public GetBulkOrderItemSalesSkusByIdQueryHandler(IBulkOrderItemQueryService bulkOrderItemQueryService)
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
    }

    /// <inheritdoc />
    public Task<List<BulkOrderItemSalesSkuInfoDto>> HandleAsync(GetBulkOrderItemSalesSkusByIdQuery query, CancellationToken cancellationToken)
    {
        return _bulkOrderItemQueryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
