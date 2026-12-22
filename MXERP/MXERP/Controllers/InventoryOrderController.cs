using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.InventoryOrders.Commands;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 盘点单接口(对应 Java InventoryOrderController)
/// </summary>
[Tags("盘点单管理")]
public sealed class InventoryOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public InventoryOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 盘点单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("盘点单分页列表")]
    [Permission("System_InventoryOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<InventoryOrderDto>> Query(
        [FromQuery] GetPageInventoryOrdersQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取盘点单详情
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <returns>盘点单</returns>
    [EndpointSummary("获取盘点单详情")]
    [Permission("System_InventoryOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<InventoryOrderDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetInventoryOrderByIdQuery(id));
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <returns>产品项列表</returns>
    [EndpointSummary("获取产品列表")]
    [Permission("System_InventoryOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<InventoryOrderItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetInventoryOrderSkuInfosQuery(id));
    }

    /// <summary>
    /// 盘点单添加
    /// </summary>
    /// <param name="command">添加盘点单命令</param>
    /// <returns>新盘点单Id</returns>
    [EndpointSummary("盘点单添加")]
    [Permission("System_InventoryOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddInventoryOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 盘点单修改
    /// </summary>
    /// <param name="command">修改盘点单命令</param>
    /// <returns>盘点单Id</returns>
    [EndpointSummary("盘点单修改")]
    [Permission("System_InventoryOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyInventoryOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 盘点单审核
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <remarks>
    /// 与 Java 一致: 发的是 FinishInventoryOrderCommand, 该命令在两侧都是空操作。
    /// </remarks>
    [EndpointSummary("盘点单审核")]
    [Permission("System_InventoryOrder_Check")]
    [OperationLog]
    [HttpPut]
    public async Task Check([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的盘点单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishInventoryOrderCommand(id));
        }
    }

    /// <summary>
    /// 盘点单取消
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("盘点单取消")]
    [Permission("System_InventoryOrder_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的盘点单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelInventoryOrderCommand(id, remark));
        }
    }
}
