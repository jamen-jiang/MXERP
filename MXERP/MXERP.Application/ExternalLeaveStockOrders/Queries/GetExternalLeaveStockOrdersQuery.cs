using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 查询外部出库单列表(对应 Java GetExternalLeaveStockOrdersQuery)
/// </summary>
public sealed class GetExternalLeaveStockOrdersQuery : IQuery<List<ExternalLeaveStockOrderDto>>
{
}

/// <summary>
/// 查询外部出库单列表处理器
/// </summary>
[TransientService]
public sealed class GetExternalLeaveStockOrdersQueryHandler : IQueryHandler<GetExternalLeaveStockOrdersQuery, List<ExternalLeaveStockOrderDto>>
{
    private readonly IExternalLeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">外部出库单查询服务</param>
    public GetExternalLeaveStockOrdersQueryHandler(IExternalLeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<ExternalLeaveStockOrderDto>> HandleAsync(GetExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
