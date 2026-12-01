using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Statistics.Queries;
using MXERP.Application.Stocks.Queries;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 统计分析
/// </summary>
[Tags("统计分析")]
public sealed class StatisticsController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public StatisticsController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 获取成品每日库存统计
    /// </summary>
    /// <returns>统计结果</returns>
    [EndpointSummary("获取成品每日库存统计")]
    [HttpGet]
    public Task<List<EveryDayStockDto>> GetEndProductStock()
    {
        return _queryBus.QueryAsync(new GetEndProductStockQuery());
    }

    /// <summary>
    /// 获取半成品每日库存统计
    /// </summary>
    /// <returns>统计结果</returns>
    [EndpointSummary("获取半成品每日库存统计")]
    [HttpGet]
    public Task<List<EveryDayStockDto>> GetSemiProductStock()
    {
        return _queryBus.QueryAsync(new GetSemiProductStockQuery());
    }

    /// <summary>
    /// 获取批发订单每日来单量
    /// </summary>
    /// <returns>统计结果</returns>
    [EndpointSummary("获取批发订单每日来单量")]
    [HttpGet]
    public Task<List<EveryDayOrderQtyDto>> GetBulkOrderEveryDayQty()
    {
        return _queryBus.QueryAsync(new GetBulkOrderEveryDayQtyQuery());
    }

    /// <summary>
    /// 获取散镜订单每日来单量
    /// </summary>
    /// <returns>统计结果</returns>
    [EndpointSummary("获取散镜订单每日来单量")]
    [HttpGet]
    public Task<List<EveryDayOrderQtyDto>> GetRetailOrderEveryDayQty()
    {
        return _queryBus.QueryAsync(new GetRetailOrderEveryDayQtyQuery());
    }
}
