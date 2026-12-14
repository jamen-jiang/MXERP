using MXERP.Application.OrderEvents.Commands;
using MXERP.Application.OrderEvents.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 订单事件管理: 路由与参数形状对齐 Java 侧 OrderEventController(@RequestMapping("/OrderEvent"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/OrderEvent/{动作名}。</para>
/// <para>Java 侧 Add/Modify/Remove 标了 @OperationLog, C# 侧没有对应特性, 这里不写。</para>
/// </summary>
[Tags("订单事件管理")]
public sealed class OrderEventController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public OrderEventController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询订单事件
    /// </summary>
    /// <param name="query">分页条件(从查询串绑定 pageIndex/pageSize)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询订单事件分页列表")]
    [Permission("System_OrderEvent_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<OrderEventDto>> Query([FromQuery] GetPageOrderEventsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 订单事件详情(含部门与事件项)
    /// </summary>
    /// <param name="query">含订单事件Id的查询条件</param>
    /// <returns>订单事件</returns>
    [EndpointSummary("按Id查询订单事件详情")]
    [Permission("System_OrderEvent_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<OrderEventDto> Detail([FromQuery] GetOrderEventByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 新增订单事件
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <returns>新订单事件Id</returns>
    [EndpointSummary("新增订单事件")]
    [Permission("System_OrderEvent_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddOrderEventCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改订单事件
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>表示发送过程的任务</returns>
    [EndpointSummary("修改订单事件")]
    [Permission("System_OrderEvent_Modify")]
    [OperationLog]
    [HttpPut]
    public Task Modify([FromBody] ModifyOrderEventCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除订单事件(批量)
    /// </summary>
    /// <param name="ids">订单事件Id列表</param>
    /// <returns>表示处理过程的任务</returns>
    [EndpointSummary("删除订单事件")]
    [Permission("System_OrderEvent_Remove")]
    [OperationLog]
    [HttpDelete]
    public Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        return _commandBus.SendAsync(new RemoveOrderEventCommand(ids));
    }
}
