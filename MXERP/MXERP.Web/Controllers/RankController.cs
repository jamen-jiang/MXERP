using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Ranks.Commands;
using MXERP.Application.Ranks.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 职级管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 RankController 一一对应。
/// </remarks>
[Tags("职级管理")]
public sealed class RankController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public RankController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量职级
    /// </summary>
    /// <returns>职级列表</returns>
    [EndpointSummary("查询职级基础数据")]
    [Cacheable(CacheConst.Ranks)]
    [HttpGet]
    public Task<List<RankDto>> GetBasicRanks()
    {
        return _queryBus.QueryAsync(new GetRanksQuery());
    }

    /// <summary>
    /// 查询职级列表
    /// </summary>
    /// <returns>职级列表</returns>
    [EndpointSummary("查询职级列表")]
    [Permission("System_Rank_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<RankDto>> Query()
    {
        return _queryBus.QueryAsync(new GetRanksQuery());
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">职级Id</param>
    /// <returns>职级</returns>
    [EndpointSummary("按Id查询职级详情")]
    [Permission("System_Rank_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<RankDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetRankByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加职级命令</param>
    /// <returns>新职级Id</returns>
    [EndpointSummary("职级添加")]
    [Permission("System_Rank_Add")]
    [CacheEvict(CacheConst.Ranks)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddRankCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改职级命令</param>
    /// <returns>被修改的职级Id</returns>
    [EndpointSummary("职级修改")]
    [Permission("System_Rank_Modify")]
    [CacheEvict(CacheConst.Ranks)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyRankCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">职级Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("职级删除")]
    [Permission("System_Rank_Remove")]
    [CacheEvict(CacheConst.Ranks)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的职级");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveRankCommand(id));
        }
    }
}
