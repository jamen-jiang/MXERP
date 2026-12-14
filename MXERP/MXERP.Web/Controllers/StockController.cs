using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Stocks.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 库存管理
/// </summary>
[Tags("库存管理")]
public sealed class StockController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public StockController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 库存分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("库存分页查询")]
    [Permission("System_Stock_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<StockDto>> Query([FromQuery] GetPageStocksQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 根据产品类型、Sku、仓库获取库存
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>库存</returns>
    [EndpointSummary("获取库存")]
    [OperationLog(false)]
    [HttpGet]
    public Task<StockDto?> Detail([FromQuery] GetStockBySkuAndWarehouseQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
