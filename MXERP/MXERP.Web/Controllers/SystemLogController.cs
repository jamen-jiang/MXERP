using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SystemLogs.Queries;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 系统日志管理: 路由与参数形状对齐 Java 侧 SystemLogController(@RequestMapping("/SystemLog"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/SystemLog/{动作名}。</para>
/// </summary>
[Tags("系统日志管理")]
public sealed class SystemLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public SystemLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 系统日志分页列表
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("系统日志分页列表")]
    [Permission("System_SystemLog_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SystemLogDto>> Query([FromQuery] GetPageSystemLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
