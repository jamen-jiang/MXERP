using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.PurchaseOrders.Commands;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 采购单管理
/// </summary>
[Tags("采购单管理")]
public sealed class PurchaseOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PurchaseOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询采购单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询采购单")]
    [Permission("System_PurchaseOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<PurchaseOrderDto>> Query([FromQuery] GetPagePurchaseOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询采购单详情
    /// </summary>
    /// <param name="id">采购单Id</param>
    /// <returns>采购单</returns>
    [EndpointSummary("查询采购单详情")]
    [Permission("System_PurchaseOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PurchaseOrderDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPurchaseOrderByIdQuery(id));
    }

    /// <summary>
    /// 查询采购单产品项
    /// </summary>
    /// <param name="id">采购单Id</param>
    /// <returns>产品项列表</returns>
    [EndpointSummary("查询采购单产品项")]
    [Permission("System_PurchaseOrder_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<List<PurchaseOrderItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPurchaseOrderSkuInfosQuery(id));
    }

    /// <summary>
    /// 修改采购单
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>采购单Id</returns>
    [EndpointSummary("修改采购单")]
    [Permission("System_PurchaseOrder_Modify")]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyPurchaseOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 审核采购单
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    [EndpointSummary("审核采购单")]
    [Permission("System_PurchaseOrder_Check")]
    [HttpPut]
    [OperationLog]
    public async Task Check([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的采购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CheckPurchaseOrderCommand(id));
        }
    }

    /// <summary>
    /// 弃审采购单
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("弃审采购单")]
    [Permission("System_PurchaseOrder_UnCheck")]
    [HttpPut]
    [OperationLog]
    public async Task UnCheck([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要弃审的采购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new UnCheckPurchaseOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 完成采购单
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    [EndpointSummary("完成采购单")]
    [Permission("System_PurchaseOrder_Finish")]
    [HttpPut]
    [OperationLog]
    public async Task Finish([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要完成的采购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishPurchaseOrderCommand(id));
        }
    }

    /// <summary>
    /// 取消采购单
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("取消采购单")]
    [Permission("System_PurchaseOrder_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的采购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelPurchaseOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 从采购单生成入库单
    /// </summary>
    /// <param name="command">生成命令</param>
    /// <returns>入库单Id</returns>
    [EndpointSummary("从采购单生成入库单")]
    [Permission("System_PurchaseOrder_GenerateEnterStockOrder")]
    [HttpPut]
    [OperationLog]
    public Task<long> GenerateEnterStockOrder([FromBody] GenerateEnterStockOrderFromPurchaseOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出采购单明细列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出采购单明细列表")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportDetail([FromBody] ExportPurchaseOrderDetailsQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出采购单打印单据
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>FastReport 报表文件</returns>
    [EndpointSummary("导出采购单打印单据")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportBill([FromBody] ExportPurchaseOrderBillQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }
}
