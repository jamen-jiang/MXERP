using MXERP.Application.BulkOrders.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 按批量订单Id查询销售Sku列表(对应 Java GetBulkOrderItemSalesSkusByBulkOrderIdQuery)
/// </summary>
public sealed class GetBulkOrderItemSalesSkusByBulkOrderIdQuery : IQuery<List<BulkOrderItemSalesSkuInfoDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemSalesSkusByBulkOrderIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public GetBulkOrderItemSalesSkusByBulkOrderIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按批量订单Id查询销售Sku列表处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemSalesSkusByBulkOrderIdQueryHandler : IQueryHandler<GetBulkOrderItemSalesSkusByBulkOrderIdQuery, List<BulkOrderItemSalesSkuInfoDto>>
{
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    public GetBulkOrderItemSalesSkusByBulkOrderIdQueryHandler(IBulkOrderItemQueryService bulkOrderItemQueryService)
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
    }

    /// <inheritdoc />
    public Task<List<BulkOrderItemSalesSkuInfoDto>> HandleAsync(GetBulkOrderItemSalesSkusByBulkOrderIdQuery query, CancellationToken cancellationToken)
    {
        return _bulkOrderItemQueryService.GetItemListByBulkOrderIdAsync(query.Id, cancellationToken);
    }
}
