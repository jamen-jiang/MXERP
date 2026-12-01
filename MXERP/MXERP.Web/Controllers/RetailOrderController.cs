using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.RetailOrders.Commands;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.TripleInvoices.Commands;
using MXERP.Application.TripleInvoices.Queries;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 散镜订单接口
/// </summary>
[Tags("散镜订单管理", "散镜订单增删改查")]
public sealed class RetailOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public RetailOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 获取散镜订单列表基础数据
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("获取散镜订单列表基础数据")]
    [HttpGet]
    public Task<PagedResultDto<RetailOrderDto>> GetBasicRetailOrders([FromQuery] GetPageRetailOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 散镜订单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("散镜订单分页列表")]
    [Permission("System_RetailOrder_View")]
    [HttpGet]
    public Task<PagedResultDto<RetailOrderDto>> Query([FromQuery] GetPageRetailOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取散镜订单详情
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    /// <param name="number">散镜订单号</param>
    /// <returns>散镜订单</returns>
    [EndpointSummary("获取散镜订单详情")]
    [Permission("System_RetailOrder_View")]
    [HttpGet]
    public Task<RetailOrderDto?> Detail([FromQuery] long? id, [FromQuery] string? number)
    {
        return _queryBus.QueryAsync(new GetRetailOrderQuery(id, number));
    }

    /// <summary>
    /// 根据单号获取散镜订单
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <returns>散镜订单</returns>
    [EndpointSummary("根据单号获取散镜订单")]
    [AllowAnonymous]
    [HttpGet]
    public Task<RetailOrderDto?> GetByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetRetailOrderQuery(null, number));
    }

    /// <summary>
    /// 获取可出库列表
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <returns>散镜订单</returns>
    [EndpointSummary("获取可出库列表")]
    [HttpGet]
    public Task<RetailOrderDto?> GetCanLeaveStockByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetRetailOrderCanLeaveStockByNumberQuery(number));
    }

    /// <summary>
    /// 散镜订单添加
    /// </summary>
    /// <param name="command">添加命令</param>
    /// <returns>散镜订单号</returns>
    [EndpointSummary("散镜订单添加")]
    [Permission("System_RetailOrder_Add")]
    [HttpPost]
    public Task<string> Add([FromBody] AddRetailOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 散镜订单修改
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>散镜订单号</returns>
    [EndpointSummary("散镜订单修改")]
    [Permission("System_RetailOrder_Modify")]
    [HttpPut]
    public Task<string> Modify([FromBody] ModifyRetailOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 散镜订单审核
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单审核")]
    [Permission("System_RetailOrder_Check")]
    [HttpPut]
    public async Task Check([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要审核的散镜订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CheckRetailOrderCommand(id));
        }
    }

    /// <summary>
    /// 散镜订单弃审
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <param name="remark">备注</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单弃审")]
    [Permission("System_RetailOrder_UnCheck")]
    [HttpPut]
    public async Task UnCheck([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要弃审的散镜订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new UnCheckRetailOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 散镜订单取消
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <param name="remark">备注</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单取消")]
    [Permission("System_RetailOrder_Cancel")]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要取消的散镜订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelRetailOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 散镜订单完成
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单完成")]
    [Permission("System_RetailOrder_Finish")]
    [HttpPut]
    public async Task Finish([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要完成的散镜订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishRetailOrderCommand(id));
        }
    }

    /// <summary>
    /// 散镜订单退回
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <param name="remark">备注</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单退回")]
    [Permission("System_RetailOrder_UnFinish")]
    [HttpPut]
    public async Task UnFinish([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要退回的散镜订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new UnFinishRetailOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 散镜订单跟踪添加
    /// </summary>
    /// <param name="command">跟踪添加命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("跟踪添加")]
    [Permission("System_RetailOrder_AddTracking")]
    [HttpPut]
    public async Task AddTracking([FromBody] AddRetailOrderTrackingCommand command)
    {
        await _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出捡料单
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出捡料单")]
    [HttpPost]
    public async Task<IActionResult> ExportBill([FromBody] ExportRetailOrderBillQuery query)
    {
        foreach (long id in query.Ids)
        {
            await _commandBus.SendAsync(new PrintRetailOrderCommand(id));
        }

        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出条码贴纸
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出条码贴纸")]
    [HttpPost]
    public async Task<IActionResult> ExportBarCode([FromBody] ExportRetailOrderBarCodeQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出质保卡
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出质保卡")]
    [HttpPost]
    public async Task<IActionResult> ExportWarrantyCard([FromBody] ExportRetailOrderWarrantyCardQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出镜袋
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出镜袋")]
    [HttpPost]
    public async Task<IActionResult> ExportBag([FromBody] ExportRetailOrderBagQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出RX镜袋
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出RX镜袋")]
    [HttpPost]
    public async Task<IActionResult> ExportRxBag([FromBody] ExportRetailOrderRXBagQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出Yjjdk
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出Yjjdk")]
    [HttpPost]
    public async Task<IActionResult> ExportYjjdk([FromBody] ExportRetailOrderYjjdkQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出三联发票
    /// </summary>
    /// <param name="id">零售单Id</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出三联发票")]
    [HttpPost]
    public async Task<IActionResult> ExportTripleInvoice([FromQuery] long id)
    {
        await _commandBus.SendAsync(new AddTripleInvoiceCommand(id));

        FileDto file = await _queryBus.QueryAsync(new ExportTripleInvoiceBillQuery(id));
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }
}
