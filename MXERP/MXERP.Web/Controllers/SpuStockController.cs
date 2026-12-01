using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Application.Stocks.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 产品库存管理
/// </summary>
[Tags("产品库存管理")]
public sealed class SpuStockController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public SpuStockController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页获取产品库存列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页响应</returns>
    [EndpointSummary("分页获取产品库存列表")]
    [Permission("System_SpuStock_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SpuStockDto>> Query([FromQuery] GetPageSpuStocksQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取Sku信息列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Sku 库存列表</returns>
    [EndpointSummary("获取Sku信息列表")]
    [HttpGet]
    [OperationLog(false)]
    public Task<List<StockDto>> GetSkuInfos([FromQuery] GetSpuStockSkuInfosQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 导出产品库存明细列表
    /// </summary>
    /// <param name="query">导出明细查询</param>
    /// <returns>Excel 文件响应</returns>
    [EndpointSummary("导出产品库存明细列表")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportStockDetails([FromBody] ExportSpuStockDetailsQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }
}
