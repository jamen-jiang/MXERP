using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 查询当日来单量(对应 Java getEveryDayQty)
/// </summary>
public sealed class GetEveryDayOrderQtyQuery : IQuery<List<EveryDayOrderQtyDto>>
{
}

/// <summary>
/// 查询当日来单量处理器
/// </summary>
[TransientService]
public sealed class GetEveryDayOrderQtyQueryHandler : IQueryHandler<GetEveryDayOrderQtyQuery, List<EveryDayOrderQtyDto>>
{
    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetEveryDayOrderQtyQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理查询当日来单量
    /// </summary>
    public Task<List<EveryDayOrderQtyDto>> HandleAsync(GetEveryDayOrderQtyQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetEveryDayQtyAsync(cancellationToken);
    }
}
