using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 按批量订单Id查询销售Sku信息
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
    /// <param name="bulkOrderId">批量订单Id</param>
    public GetBulkOrderItemSalesSkusByBulkOrderIdQuery(long bulkOrderId)
    {
        BulkOrderId = bulkOrderId;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }
}

/// <summary>
/// 按批量订单Id查询销售Sku信息处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemSalesSkusByBulkOrderIdQueryHandler : IQueryHandler<GetBulkOrderItemSalesSkusByBulkOrderIdQuery, List<BulkOrderItemSalesSkuInfoDto>>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public GetBulkOrderItemSalesSkusByBulkOrderIdQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> HandleAsync(GetBulkOrderItemSalesSkusByBulkOrderIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _bulkOrderQueryService.GetSalesSkuListAsync(query.BulkOrderId, cancellationToken);
    }
}
