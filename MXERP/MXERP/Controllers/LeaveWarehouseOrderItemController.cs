using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Application.LeaveWarehouseOrderItems.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Loggings;

namespace MXERP.Controllers;

/// <summary>
/// 出仓单项管理
/// </summary>
[Tags("出仓单项管理")]
public sealed class LeaveWarehouseOrderItemController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public LeaveWarehouseOrderItemController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出仓单项分页列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出仓单项分页列表")]
    [Permission("System_LeaveWarehouseOrderItem_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> Query([FromQuery] GetPageLeaveWarehouseOrderItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
