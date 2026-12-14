using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Positions.Commands;
using MXERP.Application.Positions.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 仓位管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 PositionController 一一对应。
/// </remarks>
[Tags("仓位管理")]
public sealed class PositionController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PositionController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量仓位
    /// </summary>
    /// <returns>仓位列表</returns>
    [EndpointSummary("查询仓位基础资料列表")]
    [Cacheable(CacheConst.Positions)]
    [HttpGet]
    public Task<List<PositionDto>> GetBasicPositions()
    {
        return _queryBus.QueryAsync(new GetPositionsQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询仓位分页列表")]
    [Permission("System_Position_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<PositionDto>> Query([FromQuery] GetPagePositionsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">仓位Id</param>
    /// <returns>仓位</returns>
    [EndpointSummary("按Id查询仓位详情")]
    [Permission("System_Position_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PositionDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPositionByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加仓位命令</param>
    /// <returns>新仓位Id</returns>
    [EndpointSummary("仓位添加")]
    [Permission("System_Position_Add")]
    [CacheEvict(CacheConst.Positions)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddPositionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改仓位命令</param>
    /// <returns>被修改的仓位Id</returns>
    [EndpointSummary("仓位修改")]
    [Permission("System_Position_Modify")]
    [CacheEvict(CacheConst.Positions)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyPositionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">仓位Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("仓位删除")]
    [Permission("System_Position_Remove")]
    [CacheEvict(CacheConst.Positions)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的仓位");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemovePositionCommand(id));
        }
    }
}
