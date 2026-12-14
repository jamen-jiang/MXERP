using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.StockActionLogs.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 出入库记录
/// </summary>
/// <remarks>
/// 对应 Java 侧 StockActionLogController, 只有分页查询一个动作。
/// </remarks>
[Tags("出入库记录")]
public sealed class StockActionLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public StockActionLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出入库记录分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出入库记录分页查询")]
    [Permission("System_StockActionLog_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<StockActionLogDto>> Query([FromQuery] GetPageStockActionLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
