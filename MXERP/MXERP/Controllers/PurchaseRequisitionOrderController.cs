using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Commands;
using MXERP.Application.PurchaseRequisitionOrders.Commands;
using MXERP.Application.PurchaseRequisitionOrders.Queries;
using MXERP.Common.Responses;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 申购单管理
/// </summary>
[Tags("申购单管理")]
public sealed class PurchaseRequisitionOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PurchaseRequisitionOrderController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询申购单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询申购单")]
    [Permission("System_PurchaseRequisitionOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<PurchaseRequisitionOrderDto>> Query(
        [FromQuery] GetPagePurchaseRequisitionOrdersQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询申购单项列表
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <returns>申购单项列表</returns>
    [EndpointSummary("查询申购单项列表")]
    [Permission("System_PurchaseRequisitionOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<PurchaseRequisitionOrderItemDto>> PurchaseRequisitionOrderItems(
        [FromQuery] long id
    )
    {
        return _queryBus.QueryAsync(new GetPurchaseRequisitionOrderItemsByIdQuery(id));
    }

    /// <summary>
    /// 查询申购单详情
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="number">申购单单号</param>
    /// <returns>申购单</returns>
    [EndpointSummary("查询申购单详情")]
    [Permission("System_PurchaseRequisitionOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PurchaseRequisitionOrderDto> Detail(
        [FromQuery] long? id,
        [FromQuery] string? number
    )
    {
        return _queryBus.QueryAsync(new GetPurchaseRequisitionOrderQuery(id, number));
    }

    /// <summary>
    /// 查询申购单关联的出库计划与采购计划
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <returns>关联计划</returns>
    [EndpointSummary("查询申购单关联计划")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PurchaseRequisitionOrderPlanDto> GetPlan([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPurchaseRequisitionOrderPlanByIdQuery(id));
    }

    /// <summary>
    /// 添加申购单
    /// </summary>
    /// <param name="command">添加命令</param>
    /// <returns>申购单Id</returns>
    [EndpointSummary("添加申购单")]
    [Permission("System_PurchaseRequisitionOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<string> Add([FromBody] AddPurchaseRequisitionOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改申购单
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>申购单Id</returns>
    [EndpointSummary("修改申购单")]
    [Permission("System_PurchaseRequisitionOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<string> Modify([FromBody] ModifyPurchaseRequisitionOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 提交申购单
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("提交申购单")]
    [Permission("System_PurchaseRequisitionOrder_Commit")]
    [OperationLog]
    [HttpPut]
    public async Task Commit([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要提交的申购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CommitPurchaseRequisitionOrderCommand(id));
        }
    }

    /// <summary>
    /// 取消申购单
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <param name="remark">备注（可空）</param>
    /// <returns>任务</returns>
    [EndpointSummary("取消申购单")]
    [Permission("System_PurchaseRequisitionOrder_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的申购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelPurchaseRequisitionOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 申购单采购审核
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("申购单采购审核")]
    [Permission("System_PurchaseRequisitionOrder_PurchaseCheck")]
    [OperationLog]
    [HttpPut]
    public async Task PurchaseCheck([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的申购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new PurchaseCheckPurchaseRequisitionOrderCommand(id));
        }
    }

    /// <summary>
    /// 申购单自动分配
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("申购单自动分配")]
    [Permission("System_PurchaseRequisitionOrder_AutomaticAssign")]
    [OperationLog]
    [HttpPut]
    public async Task AutomaticAssign([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要自动分配的申购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AutomaticAssignPurchaseRequisitionOrderCommand(id));
        }
    }

    /// <summary>
    /// 申购单全部定制
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("申购单全部定制")]
    [Permission("System_PurchaseRequisitionOrder_AllCustomized")]
    [OperationLog]
    [HttpPut]
    public async Task AllCustomized([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要全部定制的申购单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AllCustomizedPurchaseRequisitionOrderCommand(id));
        }
    }

    /// <summary>
    /// 申购单手动分配
    /// </summary>
    /// <param name="command">分配命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("申购单手动分配")]
    [Permission("System_PurchaseRequisitionOrder_Assign")]
    [OperationLog]
    [HttpPost]
    public Task Assign([FromBody] AssignPurchaseRequisitionOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 由申购单生成出库批次
    /// </summary>
    /// <param name="command">生成命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("由申购单生成出库批次")]
    [Permission("System_PurchaseRequisitionOrder_GenerateLeaveStockBatch")]
    [OperationLog]
    [HttpPost]
    public Task GenerateLeaveStockBatch(
        [FromBody] GenerateLeaveStockBatchFromPurchaseRequisitionOrderCommand command
    )
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 由申购单生成采购批次
    /// </summary>
    /// <param name="command">生成命令</param>
    /// <returns>采购批次Id</returns>
    [EndpointSummary("由申购单生成采购批次")]
    [Permission("System_PurchaseRequisitionOrder_GeneratePurchaseBatch")]
    [OperationLog]
    [HttpPost]
    public Task<long> GeneratePurchaseBatch(
        [FromBody] GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand command
    )
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出申购单打印单据
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>FastReport 报表文件</returns>
    [EndpointSummary("导出申购单打印单据")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportBill(
        [FromBody] ExportPurchaseRequisitionOrderBillQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
