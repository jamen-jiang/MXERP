using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.WorkSteps.Commands;
using MXERP.Application.WorkSteps.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 工作步骤接口(对应 Java WorkStepController)
/// </summary>
[Tags("工作步骤管理")]
public sealed class WorkStepController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public WorkStepController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询工作步骤基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>工作步骤列表</returns>
    [EndpointSummary("查询工作步骤基础资料列表")]
    [Cacheable(CacheConst.WorkSteps)]
    [HttpGet]
    public Task<List<WorkStepDto>> GetBasicWorkSteps([FromQuery] GetWorkStepsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询工作步骤分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询工作步骤分页列表")]
    [Permission("System_WorkStep_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<WorkStepDto>> Query([FromQuery] GetPageWorkStepsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询工作步骤详情
    /// </summary>
    /// <param name="id">工作步骤Id</param>
    /// <returns>工作步骤</returns>
    [EndpointSummary("按Id查询工作步骤详情")]
    [Permission("System_WorkStep_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<WorkStepDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetWorkStepByIdQuery(id));
    }

    /// <summary>
    /// 工作步骤添加
    /// </summary>
    /// <param name="command">添加工作步骤命令</param>
    /// <returns>新工作步骤Id</returns>
    [EndpointSummary("工作步骤添加")]
    [Permission("System_WorkStep_Add")]
    [CacheEvict(CacheConst.WorkSteps)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddWorkStepCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工作步骤修改
    /// </summary>
    /// <param name="command">修改工作步骤命令</param>
    [EndpointSummary("工作步骤修改")]
    [Permission("System_WorkStep_Modify")]
    [CacheEvict(CacheConst.WorkSteps)]
    [OperationLog]
    [HttpPut]
    public Task Modify([FromBody] ModifyWorkStepCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工作步骤删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("工作步骤删除")]
    [Permission("System_WorkStep_Remove")]
    [CacheEvict(CacheConst.WorkSteps)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的工作步骤");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveWorkStepCommand(id));
        }
    }
}
