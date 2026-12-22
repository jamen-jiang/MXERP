using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.EnterStockOrders.Commands;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Common.Responses;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 入库单接口(对应 Java EnterStockOrderController)
/// </summary>
[Tags("入库单管理")]
public sealed class EnterStockOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public EnterStockOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 入库单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("入库单分页列表")]
    [Permission("System_EnterStockOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<EnterStockOrderDto>> Query(
        [FromQuery] GetPageEnterStockOrdersQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取入库单详情
    /// </summary>
    /// <param name="id">入库单Id(可空)</param>
    /// <param name="number">入库单号(可空)</param>
    /// <returns>入库单</returns>
    [EndpointSummary("获取入库单详情")]
    [Permission("System_EnterStockOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<EnterStockOrderDto> Detail([FromQuery] long? id, [FromQuery] string? number)
    {
        return _queryBus.QueryAsync(new GetEnterStockOrderQuery(id, number));
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    /// <param name="id">入库单Id</param>
    /// <returns>产品项列表</returns>
    [EndpointSummary("获取产品列表")]
    [Permission("System_EnterStockOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<EnterStockOrderItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetEnterStockOrderSkuInfosQuery(id));
    }

    /// <summary>
    /// 入库单添加
    /// </summary>
    /// <param name="command">添加入库单命令</param>
    /// <returns>新入库单号(与 Java 一致, 返回单号而非Id)</returns>
    [EndpointSummary("入库单添加")]
    [Permission("System_EnterStockOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<string> Add([FromBody] AddEnterStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 入库单修改
    /// </summary>
    /// <param name="command">修改入库单命令</param>
    /// <returns>入库单号</returns>
    [EndpointSummary("入库单修改")]
    [Permission("System_EnterStockOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<string> Modify([FromBody] ModifyEnterStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 入库单审核
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("入库单审核")]
    [Permission("System_EnterStockOrder_Check")]
    [OperationLog]
    [HttpPut]
    public async Task Check([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的入库单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishEnterStockOrderCommand(id));
        }
    }

    /// <summary>
    /// 入库单取消
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("入库单取消")]
    [Permission("System_EnterStockOrder_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的入库单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelEnterStockOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 生成红冲入库单
    /// </summary>
    /// <param name="command">生成红冲入库单命令</param>
    /// <returns>红冲入库单Id</returns>
    [EndpointSummary("生成红冲入库单")]
    [Permission("System_EnterStockOrder_Reversal")]
    [OperationLog]
    [HttpPost]
    public Task<long> Reversal([FromBody] GenerateRedEnterStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出入库单明细列表
    /// </summary>
    /// <param name="query">导出入库单明细查询条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出入库单明细列表")]
    [Permission("System_EnterStockOrder_View")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetail(
        [FromBody] ExportEnterStockOrderDetailsQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);

        return Download(file);
    }
}
