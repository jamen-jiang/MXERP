using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.PurchaseBatchItems.Queries;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Common.Responses;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 采购批次项管理
/// </summary>
[Tags("采购批次项管理")]
public sealed class PurchaseBatchItemController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public PurchaseBatchItemController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 采购批次项分页列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("采购批次项分页列表")]
    [Permission("System_PurchaseBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<PurchaseBatchItemExpandedDto>> Query([FromQuery] GetPagePurchaseBatchItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 导出采购批次项明细列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出采购批次项明细列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetail(
        [FromBody] ExportPurchaseBatchItemDetailsQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 导出采购批次项明细汇总列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出采购批次项明细汇总列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetailSummary(
        [FromBody] ExportPurchaseBatchItemDetailSummarysQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
