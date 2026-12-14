using MXERP.Application.RetailOrders.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Statistics.Queries;

/// <summary>
/// 获取散镜订单每日来单量
/// </summary>
public sealed class GetRetailOrderEveryDayQtyQuery : IQuery<List<EveryDayOrderQtyDto>>
{
}

/// <summary>
/// 获取散镜订单每日来单量处理器
/// </summary>
[TransientService]
public sealed class GetRetailOrderEveryDayQtyQueryHandler : IQueryHandler<GetRetailOrderEveryDayQtyQuery, List<EveryDayOrderQtyDto>>
{
    private readonly IRetailOrderQueryService _retailOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderQueryService">散镜订单查询服务</param>
    public GetRetailOrderEveryDayQtyQueryHandler(IRetailOrderQueryService retailOrderQueryService)
    {
        _retailOrderQueryService = retailOrderQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task<List<EveryDayOrderQtyDto>> HandleAsync(GetRetailOrderEveryDayQtyQuery query, CancellationToken cancellationToken = default)
    {
        return _retailOrderQueryService.GetEveryDayQtyAsync(cancellationToken);
    }
}
