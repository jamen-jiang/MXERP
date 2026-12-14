using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 按单号查询可出库的散镜订单(对应 Java GetRetailOrderCanLeaveStockByNumberQuery)
/// </summary>
public sealed class GetRetailOrderCanLeaveStockByNumberQuery : IQuery<RetailOrderDto?>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">散镜订单号</param>
    public GetRetailOrderCanLeaveStockByNumberQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string Number { get; }
}

/// <summary>
/// 按单号查询可出库的散镜订单处理器
/// </summary>
[TransientService]
public sealed class GetRetailOrderCanLeaveStockByNumberQueryHandler : IQueryHandler<GetRetailOrderCanLeaveStockByNumberQuery, RetailOrderDto?>
{
    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetRetailOrderCanLeaveStockByNumberQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理按单号查询可出库的散镜订单
    /// </summary>
    public Task<RetailOrderDto?> HandleAsync(GetRetailOrderCanLeaveStockByNumberQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetCanLeaveStockByNumberAsync(query.Number, cancellationToken);
    }
}
