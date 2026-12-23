using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.LeaveStockBatchItems.Queries;
using MXERP.Common.Responses;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 出库批次项管理
/// </summary>
[Tags("出库批次项管理")]
public sealed class LeaveStockBatchItemController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public LeaveStockBatchItemController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出库批次项分页列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出库批次项分页列表")]
    [Permission("System_LeaveStockBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<LeaveStockBatchItemExpandedDto>> Query([FromQuery] GetPageLeaveStockBatchItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按单号查询可开单的出库批次项列表
    /// </summary>
    /// <param name="number">出库批次号或散镜订单号</param>
    /// <returns>出库批次项列表</returns>
    [EndpointSummary("按单号查询可开单的出库批次项列表")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<LeaveStockBatchItemExpandedDto>> GetByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetLeaveStockBatchItemsByNumberQuery(number));
    }

    /// <summary>
    /// 导出出库批次项明细列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出出库批次项明细列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetail(
        [FromBody] ExportLeaveStockBatchItemDetailsQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 导出出库批次项装箱列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出出库批次项装箱列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportPackingList(
        [FromBody] ExportLeaveStockBatchItemPackingListQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
