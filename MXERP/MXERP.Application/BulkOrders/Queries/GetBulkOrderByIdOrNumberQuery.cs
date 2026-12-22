using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 按Id或单号获取批量订单
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetBulkOrderByIdOrNumberQuery。
/// </remarks>
public sealed class GetBulkOrderQuery : IQuery<BulkOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderQuery() { }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id(可空)</param>
    public GetBulkOrderQuery(long? id)
        : this(id, null) { }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id(可空)</param>
    /// <param name="number">批量订单号(可空)</param>
    public GetBulkOrderQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 批量订单Id(可空)
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// 批量订单号(可空)
    /// </summary>
    public string? Number { get; set; }
}

/// <summary>
/// 按Id或单号获取批量订单处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderQueryHandler : IQueryHandler<GetBulkOrderQuery, BulkOrderDto>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public GetBulkOrderQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto> HandleAsync(
        GetBulkOrderQuery query,
        CancellationToken cancellationToken = default
    )
    {
        return await _bulkOrderQueryService.GetByIdOrNumberAsync(
                query.Id,
                query.Number,
                cancellationToken
            ) ?? throw new UserFriendlyException("批量订单不存在!");
    }
}
