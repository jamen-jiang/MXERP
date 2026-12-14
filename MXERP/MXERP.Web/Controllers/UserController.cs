using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Users.Commands;
using MXERP.Application.Users.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 用户管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 UserController 一一对应。
/// </remarks>
[Tags("用户管理")]
public sealed class UserController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public UserController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询用户分页列表")]
    [Permission("System_User_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<UserDto>> Query([FromQuery] GetPageUsersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">用户Id</param>
    /// <returns>用户</returns>
    [EndpointSummary("按Id查询用户详情")]
    [Permission("System_User_View", "System_User_Modify")]
    [OperationLog(false)]
    [HttpGet]
    public Task<UserDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetUserByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加用户命令</param>
    /// <returns>新用户Id</returns>
    [EndpointSummary("用户添加")]
    [Permission("System_User_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddUserCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改用户命令</param>
    /// <returns>被修改的用户Id</returns>
    [EndpointSummary("用户修改")]
    [Permission("System_User_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyUserCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">用户Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("用户删除")]
    [Permission("System_User_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的用户");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveUserCommand(id));
        }
    }

    /// <summary>
    /// 获取当前登录用户详情
    /// </summary>
    /// <returns>用户</returns>
    [EndpointSummary("获取当前登录用户详情")]
    [HttpGet]
    public Task<UserDto?> GetCurrentUser()
    {
        return _queryBus.QueryAsync(new GetCurrentUserQuery());
    }
}
