using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.PurchaseBatches.Commands;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 采购批次管理
/// </summary>
[Tags("采购批次管理")]
public sealed class PurchaseBatchController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PurchaseBatchController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询采购批次
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>采购批次分页结果</returns>
    [EndpointSummary("分页查询采购批次")]
    [Permission("System_PurchaseBatch_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<PurchaseBatchDto>> Query([FromQuery] GetPagePurchaseBatchsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取采购批次详情
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <returns>采购批次详情</returns>
    [EndpointSummary("获取采购批次详情")]
    [Permission("System_PurchaseBatch_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PurchaseBatchDto?> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPurchaseBatchByIdQuery(id));
    }

    /// <summary>
    /// 按关联单据获取采购批次
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id</param>
    /// <returns>采购批次列表</returns>
    [EndpointSummary("按关联单据获取采购批次")]
    [HttpGet]
    [OperationLog(false)]
    public Task<List<PurchaseBatchDto>> GetByRelation(
        [FromQuery] string relationType,
        [FromQuery] long relationId,
        [FromQuery] long? relationItemId)
    {
        return _queryBus.QueryAsync(new GetPurchaseBatchsByRelationQuery(relationType, relationId, relationItemId));
    }

    /// <summary>
    /// 获取采购批次产品明细
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <returns>采购批次项列表</returns>
    [EndpointSummary("获取采购批次产品明细")]
    [Permission("System_PurchaseBatch_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<List<PurchaseBatchItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPurchaseBatchSkuInfosQuery(id));
    }

    /// <summary>
    /// 审核采购批次
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    /// <param name="remark">备注</param>
    [EndpointSummary("审核采购批次")]
    [Permission("System_PurchaseBatch_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task Check([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要审核的采购批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CheckPurchaseBatchCommand(id, remark));
        }
    }

    /// <summary>
    /// 弃审采购批次
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    /// <param name="remark">备注</param>
    [EndpointSummary("弃审采购批次")]
    [Permission("System_PurchaseBatch_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task UnCheck([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要弃审的采购批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new UnCheckPurchaseBatchCommand(id, remark));
        }
    }

    /// <summary>
    /// 取消采购批次
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    /// <param name="remark">备注</param>
    [EndpointSummary("取消采购批次")]
    [Permission("System_PurchaseBatch_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的采购批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelPurchaseBatchCommand(id, remark));
        }
    }

    /// <summary>
    /// 导出采购批次明细
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    /// <param name="qtyType">数量类型</param>
    /// <returns>压缩包文件</returns>
    [EndpointSummary("导出采购批次明细")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportDetail([FromBody] long[] ids, [FromQuery] string? qtyType)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportPurchaseBatchDetailsQuery(ids.ToList(), qtyType));
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出采购批次明细汇总
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    /// <param name="qtyType">数量类型</param>
    /// <returns>压缩包文件</returns>
    [EndpointSummary("导出采购批次明细汇总")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportDetailSummary([FromBody] long[] ids, [FromQuery] string? qtyType)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportPurchaseBatchDetailSummarysQuery(ids.ToList(), qtyType));
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 从采购批次生成出库批次
    /// </summary>
    /// <param name="command">生成出库批次命令</param>
    [EndpointSummary("从采购批次生成出库批次")]
    [Permission("System_PurchaseBatch_GenerateLeaveStockBatch")]
    [HttpPost]
    [OperationLog]
    public async Task GenerateLeaveStockBatch([FromBody] GenerateLeaveStockBatchFromPurchaseBatchCommand command)
    {
        await _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 自动从采购批次生成出库批次
    /// </summary>
    /// <param name="ids">采购批次Id集合</param>
    [EndpointSummary("自动从采购批次生成出库批次")]
    [Permission("System_PurchaseBatch_AutomaticGenerateLeaveStockBatch")]
    [HttpPut]
    [OperationLog]
    public async Task AutomaticGenerateLeaveStockBatch([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要生成出库批次的采购批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new AutomaticGenerateLeaveStockBatchFromPurchaseBatchCommand(id));
        }
    }

    /// <summary>
    /// 从采购批次生成采购单
    /// </summary>
    /// <param name="command">生成采购单命令</param>
    [EndpointSummary("从采购批次生成采购单")]
    [Permission("System_PurchaseBatch_GeneratePurchaseOrder")]
    [HttpPost]
    [OperationLog]
    public async Task GeneratePurchaseOrder([FromBody] GeneratePurchaseOrderFromPurchaseBatchesCommand command)
    {
        await _commandBus.SendAsync(command);
    }
}

