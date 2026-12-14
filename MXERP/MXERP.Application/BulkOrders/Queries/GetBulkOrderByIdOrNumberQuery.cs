using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 按Id或单号获取批量订单
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetBulkOrderByIdOrNumberQuery。
/// </remarks>
public sealed class GetBulkOrderByIdOrNumberQuery : IQuery<BulkOrderDto?>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderByIdOrNumberQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id(可空)</param>
    public GetBulkOrderByIdOrNumberQuery(long? id) : this(id, null)
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id(可空)</param>
    /// <param name="number">批量订单号(可空)</param>
    public GetBulkOrderByIdOrNumberQuery(long? id, string? number)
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
public sealed class GetBulkOrderByIdOrNumberQueryHandler : IQueryHandler<GetBulkOrderByIdOrNumberQuery, BulkOrderDto?>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public GetBulkOrderByIdOrNumberQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> HandleAsync(GetBulkOrderByIdOrNumberQuery query, CancellationToken cancellationToken = default)
    {
        return await _bulkOrderQueryService.GetByIdOrNumberAsync(query, cancellationToken);
    }
}
