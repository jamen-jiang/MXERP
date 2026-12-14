using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.ExternalOrderLogs.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 外部订单日志管理: 路由与参数形状对齐 Java 侧 ExternalOrderLogController(@RequestMapping("/ExternalOrderLog"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/ExternalOrderLog/{动作名}。</para>
/// </summary>
[Tags("外部订单日志管理")]
public sealed class ExternalOrderLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public ExternalOrderLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询外部订单日志分页列表")]
    [Permission("System_ExternalOrderLog_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<ExternalOrderLogDto>> Query([FromQuery] GetPageExternalOrderLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
