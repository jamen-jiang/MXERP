using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 查询外部出库单详情(对应 Java GetExternalLeaveStockOrderByIdQuery)
/// </summary>
public sealed class GetExternalLeaveStockOrderByIdQuery : IQuery<ExternalLeaveStockOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetExternalLeaveStockOrderByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">外部出库单Id</param>
    public GetExternalLeaveStockOrderByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 外部出库单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 查询外部出库单详情处理器
/// </summary>
[TransientService]
public sealed class GetExternalLeaveStockOrderByIdQueryHandler : IQueryHandler<GetExternalLeaveStockOrderByIdQuery, ExternalLeaveStockOrderDto>
{
    private readonly IExternalLeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">外部出库单查询服务</param>
    public GetExternalLeaveStockOrderByIdQueryHandler(IExternalLeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<ExternalLeaveStockOrderDto> HandleAsync(GetExternalLeaveStockOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("外部出库单不存在!");
    }
}
