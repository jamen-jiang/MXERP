using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 按Id查询批量订单项(对应 Java GetBulkOrderItemByIdQuery)
/// </summary>
public sealed class GetBulkOrderItemByIdQuery : IQuery<BulkOrderItemViewResponse>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public GetBulkOrderItemByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询批量订单项处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemByIdQueryHandler : IQueryHandler<GetBulkOrderItemByIdQuery, BulkOrderItemViewResponse>
{
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    public GetBulkOrderItemByIdQueryHandler(IBulkOrderItemQueryService bulkOrderItemQueryService)
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
    }

    /// <inheritdoc />
    public async Task<BulkOrderItemViewResponse> HandleAsync(GetBulkOrderItemByIdQuery query, CancellationToken cancellationToken)
    {
        return await _bulkOrderItemQueryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("批量订单项不存在!");
    }
}
