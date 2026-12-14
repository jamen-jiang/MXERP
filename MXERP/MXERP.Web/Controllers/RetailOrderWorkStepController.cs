using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.RetailOrderWorkSteps.Commands;
using MXERP.Application.RetailOrderWorkSteps.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 散镜订单工作步骤接口(对应 Java RetailOrderWorkStepController)
/// </summary>
[Tags("散镜订单工作步骤管理")]
public sealed class RetailOrderWorkStepController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public RetailOrderWorkStepController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询散镜订单工作步骤基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>散镜订单工作步骤列表</returns>
    [EndpointSummary("查询散镜订单工作步骤基础资料列表")]
    [Cacheable(CacheConst.RetailOrderWorkSteps)]
    [HttpGet]
    public Task<List<RetailOrderWorkStepDto>> GetBasicRetailOrderWorkSteps([FromQuery] GetRetailOrderWorkStepsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询散镜订单工作步骤分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询散镜订单工作步骤分页列表")]
    [Permission("System_RetailOrderWorkStep_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<RetailOrderWorkStepDto>> Query([FromQuery] GetPageRetailOrderWorkStepsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询散镜订单工作步骤详情
    /// </summary>
    /// <param name="id">散镜订单工作步骤Id</param>
    /// <returns>散镜订单工作步骤</returns>
    [EndpointSummary("按Id查询散镜订单工作步骤详情")]
    [Permission("System_RetailOrderWorkStep_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<RetailOrderWorkStepDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetRetailOrderWorkStepByIdQuery(id));
    }

    /// <summary>
    /// 散镜订单工作步骤添加
    /// </summary>
    /// <param name="command">添加散镜订单工作步骤命令</param>
    /// <returns>新散镜订单工作步骤Id</returns>
    [EndpointSummary("散镜订单工作步骤添加")]
    [Permission("System_RetailOrderWorkStep_Add")]
    [CacheEvict(CacheConst.RetailOrderWorkSteps)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddRetailOrderWorkStepCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 散镜订单工作步骤修改
    /// </summary>
    /// <param name="command">修改散镜订单工作步骤命令</param>
    [EndpointSummary("散镜订单工作步骤修改")]
    [Permission("System_RetailOrderWorkStep_Modify")]
    [CacheEvict(CacheConst.RetailOrderWorkSteps)]
    [OperationLog]
    [HttpPut]
    public Task Modify([FromBody] ModifyRetailOrderWorkStepCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 散镜订单工作步骤删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("散镜订单工作步骤删除")]
    [Permission("System_RetailOrderWorkStep_Remove")]
    [CacheEvict(CacheConst.RetailOrderWorkSteps)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的散镜订单工作步骤");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveRetailOrderWorkStepCommand(id));
        }
    }
}
