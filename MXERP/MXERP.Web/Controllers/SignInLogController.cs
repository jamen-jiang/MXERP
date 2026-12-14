using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SignInLogs.Queries;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 登录日志管理: 路由与参数形状对齐 Java 侧 SignInLogController(@RequestMapping("/SignInLog"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/SignInLog/{动作名}。</para>
/// </summary>
[Tags("登录日志管理")]
public sealed class SignInLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public SignInLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询登录日志分页列表
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询登录日志分页列表")]
    [Permission("System_SignInLog_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SignInLogDto>> Query([FromQuery] GetPageSignInLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}

