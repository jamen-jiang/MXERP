using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using MXERP.Application.LeaveStockOrders.Commands;
using MXERP.Application.LeaveStockOrders.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 出库单接口(对应 Java LeaveStockOrderController)
/// </summary>
/// <remarks>
/// Java 侧 /LeaveStockOrder 下的动作逐个映射, 无 Remove。
/// <para>GetSortingData 在 Java 侧是 @PermitAll(匿名可访问), 且从裸 query string 里猜波次号,
/// 这里保留同样的兜底逻辑, 对应 [AllowAnonymous]。</para>
/// </remarks>
[Tags("出库单管理")]
public sealed class LeaveStockOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public LeaveStockOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出库单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出库单分页列表")]
    [Permission("System_LeaveStockOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<LeaveStockOrderDto>> Query([FromQuery] GetPageLeaveStockOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取出库单详情
    /// </summary>
    /// <param name="id">出库单Id(可空)</param>
    /// <param name="number">出库单号(可空)</param>
    /// <returns>出库单</returns>
    [EndpointSummary("获取出库单详情")]
    [Permission("System_LeaveStockOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<LeaveStockOrderDto?> Detail([FromQuery] long? id, [FromQuery] string? number)
    {
        return _queryBus.QueryAsync(new GetLeaveStockOrderQuery(id, number));
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    /// <param name="id">出库单Id</param>
    /// <returns>产品项列表</returns>
    [EndpointSummary("获取产品列表")]
    [Permission("System_LeaveStockOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<List<LeaveStockOrderItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetLeaveStockOrderSkuInfosQuery(id));
    }

    /// <summary>
    /// 出库单添加
    /// </summary>
    /// <param name="command">添加出库单命令</param>
    /// <returns>新出库单号(与 Java 一致, 返回单号而非Id)</returns>
    [EndpointSummary("出库单添加")]
    [Permission("System_LeaveStockOrder_Add")]
    [HttpPost]
    [OperationLog]
    public Task<string> Add([FromBody] AddLeaveStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 出库单修改
    /// </summary>
    /// <param name="command">修改出库单命令</param>
    /// <returns>出库单号</returns>
    [EndpointSummary("出库单修改")]
    [Permission("System_LeaveStockOrder_Modify")]
    [HttpPut]
    [OperationLog]
    public Task<string> Modify([FromBody] ModifyLeaveStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 出库单审核
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("出库单审核")]
    [Permission("System_LeaveStockOrder_Check")]
    [HttpPut]
    [OperationLog]
    public async Task Check([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的出库单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishLeaveStockOrderCommand(id));
        }
    }

    /// <summary>
    /// 出库单取消
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("出库单取消")]
    [Permission("System_LeaveStockOrder_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的出库单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelLeaveStockOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 生成红冲出库单
    /// </summary>
    /// <param name="command">生成红冲出库单命令</param>
    /// <returns>红冲出库单Id</returns>
    [EndpointSummary("生成红冲出库单")]
    [Permission("System_LeaveStockOrder_Reversal")]
    [HttpPost]
    [OperationLog]
    public Task<long> Reversal([FromBody] GenerateRedLeaveStockOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出入库单明细列表
    /// </summary>
    /// <param name="ids">出库单Id列表</param>
    /// <returns>zip 文件</returns>
    [EndpointSummary("导出出库单明细列表")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportDetail([FromBody] long[] ids)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportLeaveStockOrderDetailsQuery(ids.ToList()));

        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出产品用量明细
    /// </summary>
    /// <param name="query">产品用量明细查询</param>
    /// <returns>zip 文件</returns>
    [EndpointSummary("导出产品用量明细")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportSpuUsageDetails([FromBody] ExportSpuUsageDetailsQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);

        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 获取分拣数据(匿名可访问)
    /// </summary>
    /// <param name="code">波次号/快递单号/客户代码(可空, 为空时从 query string 里猜)</param>
    /// <returns>分拣数据列表</returns>
    [EndpointSummary("获取分拣数据")]
    [AllowAnonymous]
    [HttpGet]
    public async Task<List<SortingDataDto>> GetSortingData([FromQuery] string? code)
    {
        string? value = ResolveWaveCode(code);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new UserFriendlyException($"没拿到数据: queryStr={Request.QueryString.Value}");
        }

        return await _queryBus.QueryAsync(new GetSortingDataByWaveCodeQuery(value));
    }

    /// <summary>
    /// 从 query string 里挑出波次号: 优先 code/wave/sort 这类参数名, 兜底取唯一参数
    /// </summary>
    /// <param name="code">已绑定的 code 参数</param>
    /// <returns>波次号</returns>
    private string? ResolveWaveCode(string? code)
    {
        if (!string.IsNullOrWhiteSpace(code))
        {
            return code;
        }

        foreach (KeyValuePair<string, StringValues> pair in Request.Query)
        {
            if (!pair.Key.Contains("wave", StringComparison.OrdinalIgnoreCase)
                && !pair.Key.Contains("code", StringComparison.OrdinalIgnoreCase)
                && !pair.Key.Contains("sort", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string? candidate = pair.Value.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
            if (!string.IsNullOrWhiteSpace(candidate))
            {
                return candidate;
            }
        }

        if (Request.Query.Count != 1)
        {
            return null;
        }

        return Request.Query.First().Value.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
    }
}
