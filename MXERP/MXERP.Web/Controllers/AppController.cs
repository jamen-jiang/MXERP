using MXERP.Application.Apps.Commands;
using MXERP.Application.Apps.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 应用管理: 路由与参数形状对齐 Java 侧 AppController(@RequestMapping("/App"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/App/{动作名}。</para>
/// </summary>
[Tags("应用管理")]
public sealed class AppController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public AppController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量应用
    /// </summary>
    /// <returns>应用列表</returns>
    [EndpointSummary("获取应用基础数据")]
    [Cacheable(CacheConst.Apps)]
    [HttpGet]
    public Task<List<AppDto>> GetBasicApps()
    {
        return _queryBus.QueryAsync(new GetAppsQuery());
    }

    /// <summary>
    /// 全部应用
    /// </summary>
    /// <returns>应用列表</returns>
    [EndpointSummary("获取应用列表")]
    [Permission("System_App_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<AppDto>> Query()
    {
        return _queryBus.QueryAsync(new GetAppsQuery());
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <returns>应用</returns>
    [EndpointSummary("获取应用详情")]
    [Permission("System_App_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<AppDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetAppByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加应用命令</param>
    /// <returns>新应用Id</returns>
    [EndpointSummary("应用添加")]
    [Permission("System_App_Add")]
    [CacheEvict(CacheConst.Apps)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddAppCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改应用命令</param>
    /// <returns>被修改的应用Id</returns>
    [EndpointSummary("应用修改")]
    [Permission("System_App_Modify")]
    [CacheEvict(CacheConst.Apps)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyAppCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 连同所有子孙应用一起软删
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("应用删除")]
    [Permission("System_App_Remove")]
    [CacheEvict(CacheConst.Apps)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery] long id)
    {
        if (id <= 0)
        {
            throw new UserFriendlyException("请选择要删除的应用");
        }

        await _commandBus.SendAsync(new RemoveAppCommand(id));
    }

    /// <summary>
    /// 获取当前用户的应用与权限标识(前端登录后拿菜单用)
    /// </summary>
    /// <returns>当前用户权限</returns>
    [EndpointSummary("获取当前用户的权限")]
    [HttpGet]
    public Task<CurrentUserPermissionDto> GetCurrentUserPermission()
    {
        return _queryBus.QueryAsync(new GetCurrentUserAppsQuery());
    }
}
