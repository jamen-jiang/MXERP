using MXERP.Application.Units.Commands;
using MXERP.Application.Units.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 单位管理: 路由与参数形状对齐 Java 侧 UnitController(@RequestMapping("/Unit"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Unit/{动作名}。</para>
/// </summary>
[Tags("单位管理")]
public sealed class UnitController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public UnitController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量单位
    /// </summary>
    /// <returns>单位列表</returns>
    [EndpointSummary("查询单位基础资料列表")]
    [Cacheable(CacheConst.Units)]
    [HttpGet]
    public Task<List<UnitDto>> GetBasicUnits()
    {
        return _queryBus.QueryAsync(new GetUnitsQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询单位分页列表")]
    [Permission("System_Unit_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<UnitDto>> Query([FromQuery] GetPageUnitsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">单位Id</param>
    /// <returns>单位</returns>
    [EndpointSummary("按Id查询单位详情")]
    [Permission("System_Unit_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<UnitDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetUnitByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加单位命令</param>
    /// <returns>新单位Id</returns>
    [EndpointSummary("单位添加")]
    [Permission("System_Unit_Add")]
    [CacheEvict(CacheConst.Units)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddUnitCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改单位命令</param>
    /// <returns>被修改的单位Id</returns>
    [EndpointSummary("单位修改")]
    [Permission("System_Unit_Modify")]
    [CacheEvict(CacheConst.Units)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyUnitCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">单位Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("单位删除")]
    [Permission("System_Unit_Remove")]
    [CacheEvict(CacheConst.Units)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的单位");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveUnitCommand(id));
        }
    }
}
