using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.BulkOrderItems.Commands;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 批量订单项接口
/// </summary>
[Tags("批量订单项管理")]
public sealed class BulkOrderItemController : ApiControllerBase
{
    /// <summary>
    /// 命令总线
    /// </summary>
    private readonly ICommandBus _commandBus;
    /// <summary>
    /// 查询总线
    /// </summary>
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器注入
    /// </summary>
    public BulkOrderItemController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 批量订单项分页列表
    /// </summary>
    [HttpGet]
    [Permission("System_BulkOrderItem_View")]
    [OperationLog(false)]
    public Task<PagedResultDto<BulkOrderItemViewResponse>> Query([FromQuery] GetPageBulkOrderItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取批量订单项详情
    /// </summary>
    [HttpGet]
    [Permission("System_BulkOrderItem_View")]
    [OperationLog(false)]
    public Task<BulkOrderItemViewResponse> Detail([FromQuery] GetBulkOrderItemByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 批量订单项自动分配
    /// </summary>
    [HttpPut]
    [Permission("System_BulkOrderItem_AutomaticAssign")]
    [OperationLog]
    public async Task AutomaticAssign([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要自动分配的批量订单项");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AutomaticAssignBulkOrderItemCommand(id));
        }
    }

    /// <summary>
    /// 批量订单项全订购
    /// </summary>
    [HttpPut]
    [Permission("System_BulkOrderItem_AllCustomized")]
    [OperationLog]
    public async Task AllCustomized([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要全订购的批量订单项");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AllCustomizedBulkOrderItemCommand(id));
        }
    }

    /// <summary>
    /// 批量订单项分配
    /// </summary>
    [HttpPost]
    [Permission("System_BulkOrderItem_Assign")]
    [OperationLog]
    public Task Assign([FromBody] AssignBulkOrderItemCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 批量订单项确认
    /// </summary>
    [HttpPut]
    [Permission("System_BulkOrderItem_Confirm")]
    [OperationLog]
    public async Task Confirm([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要确认的批量订单项");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new ConfirmBulkOrderItemCommand(id));
        }
    }

    /// <summary>
    /// 批量订单项取消确认
    /// </summary>
    [HttpPut]
    [Permission("System_BulkOrderItem_UnConfirm")]
    [OperationLog]
    public async Task UnConfirm([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消确认的批量订单项");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new UnConfirmBulkOrderItemCommand(id));
        }
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    [HttpGet]
    [Permission("System_BulkOrderItem_View")]
    [OperationLog(false)]
    public Task<List<BulkOrderItemSalesSkuInfoDto>> GetSkuInfos([FromQuery] GetBulkOrderItemSalesSkusByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 导出明细列表
    /// </summary>
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportDetail([FromBody] ExportBulkOrderItemDetailsQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 获取批量订单项计划
    /// </summary>
    [HttpGet]
    [OperationLog(false)]
    public Task<BulkOrderItemPlanDto> GetPlan([FromQuery] GetBulkOrderItemPlanByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
