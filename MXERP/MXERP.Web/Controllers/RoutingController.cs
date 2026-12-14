using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Routings.Commands;
using MXERP.Application.Routings.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 工艺路线接口(对应 Java RoutingController)
/// </summary>
[Tags("工艺路线管理")]
public sealed class RoutingController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public RoutingController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询工艺路线分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页响应</returns>
    [EndpointSummary("查询工艺路线分页列表")]
    [Permission("System_Routing_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<RoutingDto>> Query([FromQuery] GetPageRoutingsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询工艺路线详情(含工序行)
    /// </summary>
    /// <param name="query">按Id查询路线</param>
    /// <returns>路线响应</returns>
    [EndpointSummary("按Id查询工艺路线详情")]
    [Permission("System_Routing_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<RoutingDto> Detail([FromQuery] GetRoutingQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询工艺路线基础资料列表(下拉框用, 只返回未停用的)
    /// </summary>
    /// <returns>路线响应列表</returns>
    [EndpointSummary("查询工艺路线基础资料列表")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<RoutingDto>> GetBasicRoutings()
    {
        return _queryBus.QueryAsync(new GetBasicRoutingsQuery());
    }

    /// <summary>
    /// 查询路线的工序行列表
    /// </summary>
    /// <param name="query">按路线Id查询工序行</param>
    /// <returns>工序行响应列表</returns>
    [EndpointSummary("查询路线的工序行列表")]
    [Permission("System_Routing_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<RoutingStepDto>> GetSteps([FromQuery] GetRoutingStepsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 工艺路线添加
    /// </summary>
    /// <param name="command">添加路线命令</param>
    /// <returns>新路线Id</returns>
    [EndpointSummary("工艺路线添加")]
    [Permission("System_Routing_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddRoutingCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工艺路线修改
    /// </summary>
    /// <param name="command">修改路线命令</param>
    [EndpointSummary("工艺路线修改")]
    [Permission("System_Routing_Modify")]
    [OperationLog]
    [HttpPut]
    public Task Modify([FromBody] ModifyRoutingCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工艺路线工序行同步(整表同步, 用于拖拽排序后一次提交)
    /// </summary>
    /// <param name="command">同步工序行命令</param>
    [EndpointSummary("工艺路线工序行同步")]
    [Permission("System_Routing_SyncSteps")]
    [OperationLog]
    [HttpPut]
    public Task SyncSteps([FromBody] SyncRoutingStepsCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工艺路线启用
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("工艺路线启用")]
    [Permission("System_Routing_Modify")]
    [OperationLog]
    [HttpPut]
    public async Task Enable([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要启用的工艺路线");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new EnableRoutingCommand(id));
        }
    }

    /// <summary>
    /// 工艺路线停用
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("工艺路线停用")]
    [Permission("System_Routing_Modify")]
    [OperationLog]
    [HttpPut]
    public async Task Disable([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要停用的工艺路线");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new DisableRoutingCommand(id));
        }
    }

    /// <summary>
    /// 工艺路线删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("工艺路线删除")]
    [Permission("System_Routing_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的工艺路线");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveRoutingCommand(id));
        }
    }
}
