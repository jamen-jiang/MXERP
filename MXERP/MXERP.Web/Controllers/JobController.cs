using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Jobs.Commands;
using MXERP.Application.Jobs.Queries;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 定时任务管理(对应 Java JobController)
/// </summary>
[Tags("定时任务管理")]
public sealed class JobController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public JobController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询定时任务
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页查询定时任务")]
    [Permission("System_Job_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<JobDto>> Query([FromQuery] GetPageJobsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询定时任务详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>任务详情</returns>
    [EndpointSummary("查询定时任务详情")]
    [Permission("System_Job_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<JobDto> Detail([FromQuery] GetJobByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 添加定时任务
    /// </summary>
    /// <param name="command">命令</param>
    /// <returns>新任务Id</returns>
    [EndpointSummary("添加定时任务")]
    [Permission("System_Job_Add")]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddJobCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改定时任务
    /// </summary>
    /// <param name="command">命令</param>
    [EndpointSummary("修改定时任务")]
    [Permission("System_Job_Modify")]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifyJobCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除定时任务
    /// </summary>
    /// <param name="ids">任务Id集合</param>
    [EndpointSummary("删除定时任务")]
    [Permission("System_Job_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的定时任务");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveJobCommand(id));
        }
    }

    /// <summary>
    /// 启用定时任务
    /// </summary>
    /// <param name="ids">任务Id集合</param>
    [EndpointSummary("启用定时任务")]
    [Permission("System_Job_Start")]
    [HttpPut]
    [OperationLog]
    public async Task Start([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要启用的定时任务");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new StartJobCommand(id));
        }
    }

    /// <summary>
    /// 停用定时任务
    /// </summary>
    /// <param name="ids">任务Id集合</param>
    [EndpointSummary("停用定时任务")]
    [Permission("System_Job_Stop")]
    [HttpPut]
    [OperationLog]
    public async Task Stop([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要停用的定时任务");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new StopJobCommand(id));
        }
    }

    /// <summary>
    /// 立即执行定时任务
    /// </summary>
    /// <param name="id">任务Id</param>
    [EndpointSummary("立即执行定时任务")]
    [Permission("System_Job_Execute")]
    [HttpPut]
    [OperationLog]
    public Task Execute([FromQuery] long id)
    {
        return _commandBus.SendAsync(new ExecuteJobCommand(id));
    }
}
