using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.CommandLogs.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 命令日志管理: 路由与参数形状对齐 Java 侧 CommandLogController(@RequestMapping("/CommandLog"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/CommandLog/{动作名}。</para>
/// </summary>
[Tags("命令日志管理")]
public sealed class CommandLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public CommandLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询命令日志分页列表")]
    [Permission("System_CommandLog_View")]
    [HttpGet]
    public Task<PagedResultDto<CommandLogDto>> Query([FromQuery] GetPageCommandLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">命令日志Id</param>
    /// <returns>命令日志(含大字段原值)</returns>
    [EndpointSummary("按Id查询命令日志详情")]
    [Permission("System_CommandLog_View")]
    [HttpGet]
    public Task<CommandLogDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetCommandLogByIdQuery(id));
    }
}
