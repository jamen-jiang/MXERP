using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.EnterStockOrders.Commands;
using MXERP.Application.LeaveStockBatches.Commands;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.LeaveStockOrders.Commands;
using MXERP.Common.Responses;
using MXERP.Loggings;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 出库批次接口
/// </summary>
[Tags("出库批次管理")]
public sealed class LeaveStockBatchController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public LeaveStockBatchController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出库批次分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出库批次分页列表")]
    [Permission("System_LeaveStockBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<LeaveStockBatchDto>> Query(
        [FromQuery] GetPageLeaveStockBatchsQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取出库批次详情
    /// </summary>
    /// <param name="id">出库批次Id</param>
    /// <param name="number">出库批次号</param>
    /// <returns>出库批次</returns>
    [EndpointSummary("获取出库批次详情")]
    [Permission("System_LeaveStockBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<LeaveStockBatchDto> Detail([FromQuery] long? id, [FromQuery] string? number)
    {
        return _queryBus.QueryAsync(new GetLeaveStockBatchQuery(id, number));
    }

    /// <summary>
    /// 根据关联单Id获取出库批次列表
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id</param>
    /// <returns>出库批次列表</returns>
    [EndpointSummary("根据关联单Id获取出库批次列表")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<LeaveStockBatchDto>> GetByRelation(
        [FromQuery] string relationType,
        [FromQuery] long relationId,
        [FromQuery] long? relationItemId
    )
    {
        return _queryBus.QueryAsync(
            new GetLeaveStockBatchsByRelationQuery(relationType, relationId, relationItemId)
        );
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    /// <param name="id">出库批次Id</param>
    /// <returns>产品明细列表</returns>
    [EndpointSummary("获取产品列表")]
    [Permission("System_LeaveStockBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<LeaveStockBatchItemDto>> GetSkuInfos([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetLeaveStockBatchSkuInfosQuery(id));
    }

    /// <summary>
    /// 获取SPU列表
    /// </summary>
    /// <param name="query">出库批次产品查询</param>
    /// <returns>SPU明细列表</returns>
    [EndpointSummary("获取SPU列表")]
    [Permission("System_LeaveStockBatch_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<LeaveStockBatchSpuDto>> GetSpus([FromQuery] GetLeaveStockBatchSpusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 出库批次生成出库单
    /// </summary>
    /// <param name="request">生成明细</param>
    /// <returns>任务</returns>
    [EndpointSummary("出库批次生成出库单")]
    [Permission("System_LeaveStockBatch_GenerateLeaveStockOrder")]
    [OperationLog]
    [HttpPost]
    public Task GenerateLeaveStockOrder(
        [FromBody] List<GenerateLeaveStockOrderFromLeaveStockBatchPayload> request
    )
    {
        return _commandBus.SendAsync(
            new GenerateLeaveStockOrderFromLeaveStockBatchesCommand(request ?? [])
        );
    }

    /// <summary>
    /// 按出库批次号生成出库单
    /// </summary>
    /// <param name="number">出库批次号</param>
    /// <returns>出库批次</returns>
    [EndpointSummary("按出库批次号生成出库单")]
    [Permission("System_LeaveStockBatch_GenerateLeaveStockOrder")]
    [OperationLog]
    [HttpGet]
    public async Task<LeaveStockBatchDto> GenerateLeaveStockOrderFromNumber(
        [FromQuery] string number
    )
    {
        LeaveStockBatchDto? batch = await _queryBus.QueryAsync(new GetLeaveStockBatchQuery(number));
        if (batch is null)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        await _commandBus.SendAsync(
            new GenerateLeaveStockOrderFromLeaveStockBatchNumberCommand(number)
        );
        return batch;
    }

    /// <summary>
    /// 散镜订单生成出库单
    /// </summary>
    /// <param name="command">生成命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("散镜订单生成出库单")]
    [Permission("System_LeaveStockBatch_GenerateLeaveStockOrder")]
    [OperationLog]
    [HttpPut]
    public Task GenerateLeaveStockOrderFromRetailOrder(
        [FromBody] GenerateLeaveStockOrderFromRetailOrderBatchCommand command
    )
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 取消出库批次
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    /// <param name="remark">备注</param>
    /// <returns>任务</returns>
    [EndpointSummary("取消出库批次")]
    [Permission("System_LeaveStockBatch_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids, [FromQuery] string? remark)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的出库批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelLeaveStockBatchCommand(id, remark));
        }
    }

    /// <summary>
    /// 添加出库批次跟踪
    /// </summary>
    /// <param name="command">跟踪命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("添加出库批次跟踪")]
    [Permission("System_LeaveStockBatch_AddTracking")]
    [OperationLog]
    [HttpPut]
    public Task AddTracking([FromBody] AddLeaveStockBatchTrackingCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 同步出库批次工序
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("同步出库批次工序")]
    [Permission("System_LeaveStockBatch_SyncWorkSteps")]
    [OperationLog]
    [HttpPut]
    public async Task SyncWorkSteps([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要同步工序的出库批次");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new SyncLeaveStockBatchWorkStepsCommand(id));
        }
    }

    /// <summary>
    /// 导出出库批次捡料单
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出出库批次捡料单")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportPickingBill(
        [FromBody] ExportLeaveStockBatchBillQuery query
    )
    {
        foreach (long id in query.Ids)
        {
            await _commandBus.SendAsync(new PrintLeaveStockBatchCommand(id));
        }

        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 导出出库批次明细列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出出库批次明细列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetail(
        [FromBody] ExportLeaveStockBatchDetailsQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 导出出库批次装箱列表
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出出库批次装箱列表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportPackingList(
        [FromBody] ExportLeaveStockBatchPackingListQuery query
    )
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }

    /// <summary>
    /// 分页查询出库批次可开单列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询出库批次可开单列表")]
    [OperationLog(false)]
    [HttpPost]
    public Task<PagedResultDto<LeaveStockBatchBillDto>> GetBills(
        [FromBody] GetPageLeaveStockBatchBillsQuery query
    )
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按出库批次号查询可开单列表
    /// </summary>
    /// <param name="number">单号</param>
    /// <returns>可开单列表</returns>
    [EndpointSummary("按出库批次号查询可开单列表")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<LeaveStockBatchBillDto>> GetBillsByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetLeaveStockBatchBillsByNumberQuery(number));
    }

    /// <summary>
    /// 出库批次生成入库单
    /// </summary>
    /// <param name="command">生成命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("出库批次生成入库单")]
    [Permission("System_LeaveStockBatch_GenerateLeaveStockOrder")]
    [OperationLog]
    [HttpPost]
    public Task GenerateEnterStockOrder(
        [FromBody] GenerateEnterStockOrderFromLeaveStockBatchCommand command
    )
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 按出库批次号获取出库批次列表
    /// </summary>
    /// <param name="number">单号</param>
    /// <returns>出库批次列表</returns>
    [EndpointSummary("按出库批次号获取出库批次列表")]
    [AllowAnonymous]
    [HttpGet]
    public Task<List<LeaveStockBatchDto>> GetByNumber([FromQuery] string number)
    {
        return _queryBus.QueryAsync(new GetLeaveStockBatchsByNumberQuery(number));
    }
}
