using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.LeaveWarehouseOrders.Commands;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Common.Responses;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 出仓单管理
/// </summary>
[Tags("出仓单管理")]
public sealed class LeaveWarehouseOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public LeaveWarehouseOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询出仓单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询出仓单")]
    [Permission("System_LeaveWarehouseOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<LeaveWarehouseOrderDto>> Query([FromQuery] GetPageLeaveWarehouseOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询出仓单项")]
    [Permission("System_LeaveWarehouseOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<LeaveWarehouseOrderItemQueryDto>> QueryItems([FromQuery] GetPageLeaveWarehouseOrderItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取出仓单详情
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <returns>出仓单</returns>
    [EndpointSummary("获取出仓单详情")]
    [Permission("System_LeaveWarehouseOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<LeaveWarehouseOrderDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetLeaveWarehouseOrderQuery(id));
    }

    /// <summary>
    /// 获取出仓单项列表
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <returns>出仓单项列表</returns>
    [EndpointSummary("获取出仓单项列表")]
    [Permission("System_LeaveWarehouseOrder_View")]
    [HttpGet]
    public Task<List<LeaveWarehouseOrderItemDto>> GetItems([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetLeaveWarehouseOrderItemsQuery(id));
    }

    /// <summary>
    /// 新增出仓单
    /// </summary>
    /// <param name="command">命令</param>
    /// <returns>出仓单Id</returns>
    [EndpointSummary("新增出仓单")]
    [Permission("System_LeaveWarehouseOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddLeaveWarehouseOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改出仓单
    /// </summary>
    /// <param name="command">命令</param>
    [EndpointSummary("修改出仓单")]
    [Permission("System_LeaveWarehouseOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public async Task Modify([FromBody] ModifyLeaveWarehouseOrderCommand command)
    {
        await _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除出仓单
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    [EndpointSummary("删除出仓单")]
    [Permission("System_LeaveWarehouseOrder_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的出仓单");
        }
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveLeaveWarehouseOrderCommand(id));
        }
    }

    /// <summary>
    /// 批量修改创建时间
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="creationTime">创建时间</param>
    [EndpointSummary("批量修改出仓单创建时间")]
    [Permission("System_LeaveWarehouseOrder_BatchModifyCreationTime")]
    [OperationLog(false)]
    [HttpPut]
    public async Task BatchModifyCreationTime([FromQuery(Name = "ids")] long[] ids, [FromQuery] DateTime? creationTime)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要修改的出仓单");
        }
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new ModifyLeaveWarehouseOrderCreationTimeCommand(id, creationTime));
        }
    }

    /// <summary>
    /// 导出发货单
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出发货单")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportBill([FromBody] long[] ids)
    {
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new PrintLeaveWarehouseOrderCommand(id));
        }
        FileDto file = await _queryBus.QueryAsync(new ExportLeaveWarehouseOrderBillQuery(ids.ToList()));
        return Download(file);
    }

    /// <summary>
    /// 导出对账单
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="companyId">公司Id</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出对账单")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportStatementBill([FromQuery] string month, [FromQuery] long companyId)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportStatementBillQuery(month, companyId, null));
        return Download(file);
    }

    /// <summary>
    /// 导出账单
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出账单")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportInvoiceBill([FromBody] long[] ids)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportInvoiceBillQuery(ids.ToList(), null));
        return Download(file);
    }

    /// <summary>
    /// 导出InvoiceBill(Excel打包zip)
    /// </summary>
    /// <param name="query">查询条件(出仓单Id列表 + 是否显示抬头)</param>
    /// <returns>文件(zip)</returns>
    [EndpointSummary("导出InvoiceBill(Excel打包zip)")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportInvoiceBillExcelReport([FromBody] ExportInvoiceBillExcelQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 导出对账单(Excel)
    /// </summary>
    /// <param name="query">查询条件(月份 + 公司Id + 是否显示抬头)</param>
    /// <returns>文件(xlsx)</returns>
    [EndpointSummary("导出对账单(Excel)")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportStatementBillExcelReport([FromBody] ExportStatementBillExcelQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
