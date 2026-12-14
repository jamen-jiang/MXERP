using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Roles.Commands;
using MXERP.Application.Roles.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 角色管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 RoleController 一一对应。
/// </remarks>
[Tags("角色管理")]
public sealed class RoleController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public RoleController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量角色
    /// </summary>
    /// <returns>角色列表</returns>
    [EndpointSummary("查询角色基础资料列表")]
    [Cacheable(CacheConst.Roles)]
    [HttpGet]
    public Task<List<RoleDto>> GetBasicRoles()
    {
        return _queryBus.QueryAsync(new GetRolesQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询角色分页列表")]
    [Permission("System_Role_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<RoleDto>> Query([FromQuery] GetPageRolesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">角色Id</param>
    /// <returns>角色</returns>
    [EndpointSummary("按Id查询角色详情")]
    [Permission("System_Role_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<RoleDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetRoleByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加角色命令</param>
    /// <returns>新角色Id</returns>
    [EndpointSummary("角色添加")]
    [Permission("System_Role_Add")]
    [CacheEvict(CacheConst.Roles)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddRoleCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改角色命令</param>
    /// <returns>被修改的角色Id</returns>
    [EndpointSummary("角色修改")]
    [Permission("System_Role_Modify")]
    [CacheEvict(CacheConst.Roles)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyRoleCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">角色Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("角色删除")]
    [Permission("System_Role_Remove")]
    [CacheEvict(CacheConst.Roles)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的角色");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveRoleCommand(id));
        }
    }
}
