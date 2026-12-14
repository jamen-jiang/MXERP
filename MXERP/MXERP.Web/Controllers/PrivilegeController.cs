using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Privileges.Commands;
using MXERP.Application.Privileges.Queries;
using Snow.AspNetCore.Security;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 权限管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 PrivilegeController 一一对应。
/// </remarks>
[Tags("权限管理")]
public sealed class PrivilegeController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PrivilegeController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 获取权限列表
    /// </summary>
    /// <param name="query">按主账号查询权限</param>
    /// <returns>权限列表</returns>
    [EndpointSummary("获取权限列表")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<PrivilegeDto>> GetPrivileges([FromQuery] GetPrivilegesByMasterQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 变更权限
    /// </summary>
    /// <param name="command">变更权限命令</param>
    /// <returns>表示变更过程的任务</returns>
    [EndpointSummary("变更权限")]
    [OperationLog]
    [HttpPost]
    public Task ChangePrivileges([FromBody] ChangePrivilegesCommand command)
    {
        return _commandBus.SendAsync(command);
    }
}
