using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 按批量订单Id查询订单项
/// </summary>
public sealed class GetBulkOrderItemsByBulkOrderIdQuery : IQuery<List<BulkOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemsByBulkOrderIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    public GetBulkOrderItemsByBulkOrderIdQuery(long bulkOrderId)
    {
        BulkOrderId = bulkOrderId;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; set; }
}

/// <summary>
/// 按批量订单Id查询订单项处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemsByBulkOrderIdQueryHandler : IQueryHandler<GetBulkOrderItemsByBulkOrderIdQuery, List<BulkOrderItemDto>>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public GetBulkOrderItemsByBulkOrderIdQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemDto>> HandleAsync(GetBulkOrderItemsByBulkOrderIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _bulkOrderQueryService.GetItemListAsync(query.BulkOrderId, cancellationToken);
    }
}
