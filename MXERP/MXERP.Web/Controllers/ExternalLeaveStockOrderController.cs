using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.ExternalLeaveStockOrders.Commands;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Application.ExternalLeaveStockOrders.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 外部出库单接口
/// </summary>
[Tags("外部出库单管理")]
public sealed class ExternalLeaveStockOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly ExternalLeaveStockOrderService _externalLeaveStockOrderService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="externalLeaveStockOrderService">外部出库单服务</param>
    public ExternalLeaveStockOrderController(
        ICommandBus commandBus,
        IQueryBus queryBus,
        ExternalLeaveStockOrderService externalLeaveStockOrderService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _externalLeaveStockOrderService = externalLeaveStockOrderService;
    }

    /// <summary>
    /// 外部出库单分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [Permission("System_ExternalLeaveStockOrder_View")]
    [EndpointSummary("外部出库单分页列表")]
    [OperationLog(false)]
    public Task<PagedResultDto<ExternalLeaveStockOrderDto>> Query([FromQuery] GetPageExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 获取外部出库单详情
    /// </summary>
    /// <param name="query">按Id查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>外部出库单</returns>
    [HttpGet]
    [Permission("System_ExternalLeaveStockOrder_View")]
    [EndpointSummary("获取外部出库单详情")]
    [OperationLog(false)]
    public Task<ExternalLeaveStockOrderDto> Detail([FromQuery] GetExternalLeaveStockOrderByIdQuery query, CancellationToken cancellationToken)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 外部出库单添加
    /// </summary>
    /// <param name="command">添加外部出库单命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPost]
    [Permission("System_ExternalLeaveStockOrder_Add")]
    [EndpointSummary("外部出库单添加")]
    [OperationLog]
    public Task Add([FromBody] AddExternalLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        return _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 外部出库单修改
    /// </summary>
    /// <param name="command">修改外部出库单命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPut]
    [Permission("System_ExternalLeaveStockOrder_Modify")]
    [EndpointSummary("外部出库单修改")]
    [OperationLog]
    public Task Modify([FromBody] ModifyExternalLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        return _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 外部出库单取消
    /// </summary>
    /// <param name="ids">外部出库单Ids</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPut]
    [Permission("System_ExternalLeaveStockOrder_Cancel")]
    [EndpointSummary("外部出库单取消")]
    [OperationLog]
    public async Task Cancel([FromQuery] long[] ids, [FromQuery] string? remark, CancellationToken cancellationToken)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的外部出库单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelExternalLeaveStockOrderCommand(id, remark), cancellationToken);
        }
    }

    /// <summary>
    /// 外部出库单跟踪添加
    /// </summary>
    /// <param name="command">添加跟踪命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPut]
    [Permission("System_ExternalLeaveStockOrder_AddTracking")]
    [OperationResult]
    [EndpointSummary("外部出库单跟踪添加")]
    [OperationLog]
    public Task AddTracking([FromBody] AddExternalLeaveStockOrderTrackingCommand command, CancellationToken cancellationToken)
    {
        return _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 外部出库单导出打印单据
    /// </summary>
    /// <param name="query">外部出库单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件</returns>
    [HttpPost]
    [EndpointSummary("外部出库单导出打印单据")]
    [OperationLog(false)]
    public async Task<IActionResult> ExportBill([FromBody] ExportExternalLeaveStockOrderBillQuery query, CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 外部出库单导入模版导出
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件</returns>
    [HttpPost]
    [EndpointSummary("外部出库单导入模版导出")]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate(CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportExternalLeaveStockOrderImportTemplateQuery(), cancellationToken);

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 外部出库单导入
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">附件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPost]
    [Permission("System_ExternalLeaveStockOrder_Import")]
    [EndpointSummary("外部出库单导入")]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();

        return await _externalLeaveStockOrderService.ImportFileAsync(productType, stream, cancellationToken);
    }
}
