using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.ExpressOrders.Commands;
using MXERP.Application.ExpressOrders.Queries;
using MXERP.Application.ExpressOrders.Services;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using MXERP.Common.Responses;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 快递单管理
/// </summary>
[Tags("快递单管理")]
public sealed class ExpressOrderController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly ExpressOrderService _expressOrderService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="expressOrderService">快递单服务</param>
    public ExpressOrderController(ICommandBus commandBus, IQueryBus queryBus, ExpressOrderService expressOrderService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _expressOrderService = expressOrderService;
    }

    /// <summary>
    /// 快递单分页列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("快递单分页列表")]
    [Permission("System_ExpressOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<ExpressOrderDto>> Query([FromQuery] GetPageExpressOrdersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取快递单详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>快递单</returns>
    [EndpointSummary("获取快递单详情")]
    [Permission("System_ExpressOrder_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<ExpressOrderDto> Detail([FromQuery] GetExpressOrderByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 快递单添加
    /// </summary>
    /// <param name="command">添加命令</param>
    /// <returns>新快递单Id</returns>
    [EndpointSummary("快递单添加")]
    [Permission("System_ExpressOrder_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddExpressOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 快递单修改
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>快递单Id</returns>
    [EndpointSummary("快递单修改")]
    [Permission("System_ExpressOrder_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyExpressOrderCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 快递单删除
    /// </summary>
    /// <param name="ids">快递单Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("快递单删除")]
    [Permission("System_ExpressOrder_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的快递单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveExpressOrderCommand(id));
        }
    }

    /// <summary>
    /// 快递单导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("快递单导入")]
    [Permission("System_ExpressOrder_Add", "System_ExpressOrder_Modify")]
    [OperationLog]
    [HttpPost]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _expressOrderService.ImportFileAsync(stream);
    }

    /// <summary>
    /// 快递单明细导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("快递单明细导入")]
    [Permission("System_ExpressOrder_Add", "System_ExpressOrder_Modify")]
    [OperationLog]
    [HttpPost]
    public async Task<List<OperationResultDto>> ImportItem([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _expressOrderService.ImportItemAsync(stream);
    }

    /// <summary>
    /// 根据客户PO号获取快递单号列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>快递单号列表</returns>
    [EndpointSummary("根据客户PO号获取快递单号列表")]
    [HttpGet]
    public Task<List<string>> GetExpressOrderNumber([FromQuery] GetExpressOrderNumberByCustomerPONumberQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
