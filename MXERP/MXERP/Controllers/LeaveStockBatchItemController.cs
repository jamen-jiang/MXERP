using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.LeaveStockBatches.Queries;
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
}
