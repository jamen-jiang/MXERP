using MXERP.Application.BulkOrders.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 按批量订单Id查询订单项列表(对应 Java GetBulkOrderItemsByBulkOrderIdQuery)
/// </summary>
public sealed class GetBulkOrderItemsByBulkOrderIdQuery : IQuery<List<BulkOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemsByBulkOrderIdQuery() { }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public GetBulkOrderItemsByBulkOrderIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按批量订单Id查询订单项列表处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemsByBulkOrderIdQueryHandler
    : IQueryHandler<GetBulkOrderItemsByBulkOrderIdQuery, List<BulkOrderItemDto>>
{
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    public GetBulkOrderItemsByBulkOrderIdQueryHandler(
        IBulkOrderItemQueryService bulkOrderItemQueryService
    )
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
    }

    /// <inheritdoc />
    public Task<List<BulkOrderItemDto>> HandleAsync(
        GetBulkOrderItemsByBulkOrderIdQuery query,
        CancellationToken cancellationToken
    )
    {
        return _bulkOrderItemQueryService.GetListByBulkOrderIdAsync(query.Id, cancellationToken);
    }
}
