using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.BulkOrders.Services;
using MXERP.Common.Responses;
using MXERP.Domain.ExternalOrderLogs;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 批量订单接口(对应 Java BulkOrderController)
/// </summary>
[Tags("批量订单管理")]
public sealed class BulkOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly BulkOrderService _bulkOrderService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="bulkOrderService">批量订单应用服务</param>
    public BulkOrderController(
        ICommandBus commandBus,
        IQueryBus queryBus,
        BulkOrderService bulkOrderService
    )
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _bulkOrderService = bulkOrderService;
    }

    /// <summary>
    /// 查询批量订单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页响应</returns>
    [EndpointSummary("查询批量订单分页列表")]
    [Permission("System_BulkOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<BulkOrderDto>> Query([FromQuery] GetPageBulkOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按批量订单Id查询订单项
    /// </summary>
    /// <param name="query">按批量订单Id查询订单项</param>
    /// <returns>订单项列表</returns>
    [EndpointSummary("按批量订单Id查询订单项")]
    [Permission("System_BulkOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<BulkOrderItemDto>> GetItems(
        [FromQuery] GetBulkOrderItemsByBulkOrderIdQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按批量订单Id查询销售SKU行
    /// </summary>
    /// <param name="query">按批量订单Id查询销售SKU行</param>
    /// <returns>销售SKU行列表</returns>
    [EndpointSummary("按批量订单Id查询销售SKU行")]
    [Permission("System_BulkOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<BulkOrderItemSalesSkuInfoDto>> GetSkuInfos(
        [FromQuery] GetBulkOrderItemSalesSkusByBulkOrderIdQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id或单号查询批量订单详情
    /// </summary>
    /// <param name="query">按Id或单号查询</param>
    /// <returns>批量订单响应</returns>
    [EndpointSummary("按Id或单号查询批量订单详情")]
    [Permission("System_BulkOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<BulkOrderDto> Detail([FromQuery] GetBulkOrderQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 新增批量订单
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <returns>批量订单号</returns>
    [EndpointSummary("新增批量订单")]
    [Permission("System_BulkOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<string> Add([FromBody] AddBulkOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改批量订单
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>批量订单号</returns>
    [EndpointSummary("修改批量订单")]
    [Permission("System_BulkOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<string> Modify([FromBody] ModifyBulkOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 取消批量订单
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <param name="remark">备注</param>
    /// <returns>任务</returns>
    [EndpointSummary("取消批量订单")]
    [Permission("System_BulkOrder_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的批量订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelBulkOrderCommand(id, remark));
        }
    }

    /// <summary>
    /// 完成批量订单
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("完成批量订单")]
    [Permission("System_BulkOrder_Finish")]
    [OperationLog]
    [HttpPut]
    public async Task Finish([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要完成的批量订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new FinishBulkOrderCommand(id));
        }
    }

    /// <summary>
    /// 自动分配批量订单
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("自动分配批量订单")]
    [Permission("System_BulkOrder_AutomaticAssign")]
    [OperationLog]
    [HttpPut]
    public async Task AutomaticAssign([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要自动分配的批量订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AutomaticAssignBulkOrderCommand(id));
        }
    }

    /// <summary>
    /// 全定制分配批量订单
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("全定制分配批量订单")]
    [Permission("System_BulkOrder_AllCustomized")]
    [OperationLog]
    [HttpPut]
    public async Task AllCustomized([FromQuery] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要全定制分配的批量订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AllCustomizedBulkOrderCommand(id));
        }
    }

    /// <summary>
    /// 批量修改运输方式与预出货时间
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <param name="transportWay">运输方式</param>
    /// <param name="deliveryOn">预出货时间</param>
    /// <returns>任务</returns>
    [EndpointSummary("批量修改运输方式与预出货时间")]
    [Permission("System_BulkOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public async Task BatchModify(
        [FromQuery] long[] ids,
        [FromQuery] string? transportWay,
        [FromQuery] DateTime? deliveryOn
    )
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要修改的批量订单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(
                new ModifyBulkOrderDeliveryOnCommand(id, transportWay, deliveryOn)
            );
        }
    }

    /// <summary>
    /// 添加台湾订单(外部接口)
    /// </summary>
    /// <param name="request">外部批量订单请求</param>
    /// <returns>批量订单号</returns>
    [EndpointSummary("添加台湾订单")]
    [AllowAnonymous]
    [OperationLog]
    [HttpPost]
    [ExternalOrderLog(ExternalOrderLogTypeEnum.BulkOrder)]
    public Task<string> AddTWOrder([FromBody] ExternalBulkOrderRequest request)
    {
        return _bulkOrderService.AddExternalBulkOrderAsync(request);
    }

    /// <summary>
    /// 添加外部批量订单(外部接口)
    /// </summary>
    /// <param name="request">外部批量订单请求</param>
    /// <returns>批量订单号</returns>
    [EndpointSummary("添加外部批量订单")]
    [AllowAnonymous]
    [OperationLog]
    [HttpPost]
    [ExternalOrderLog(ExternalOrderLogTypeEnum.BulkOrder)]
    public Task<string> AddExternalBulkOrder([FromBody] ExternalBulkOrderRequest request)
    {
        return _bulkOrderService.AddExternalBulkOrderAsync(request);
    }

    /// <summary>
    /// 按单号查询批量订单(外部接口)
    /// </summary>
    /// <param name="number">批量订单号</param>
    /// <returns>批量订单响应</returns>
    [EndpointSummary("按单号查询批量订单")]
    [AllowAnonymous]
    [HttpGet]
    public Task<BulkOrderDto> GetByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetBulkOrderQuery(null, number));
    }

    /// <summary>
    /// 从 Excel 导入批量订单
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("从Excel导入批量订单")]
    [Permission("System_BulkOrder_Import")]
    [OperationLog]
    [HttpPost]
    public async Task Import([FromForm] string productType, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        await _bulkOrderService.ImportFromExcelAsync(productType, file.FileName, stream.ToArray());
    }

    /// <summary>
    /// 导出批量订单捡料单
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出批量订单捡料单")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportPickingBill([FromQuery] long id)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportBulkOrderBillQuery(id));

        return Download(file);
    }

    /// <summary>
    /// 导出批量订单眼镜袋
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出批量订单眼镜袋")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportYjjdk([FromBody] ExportBulkOrderYjjdkQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);

        return Download(file);
    }
}
