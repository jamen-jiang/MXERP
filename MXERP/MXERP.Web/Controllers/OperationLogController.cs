using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.OperationLogs.Queries;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 操作日志管理: 路由与参数形状对齐 Java 侧 OperationLogController(@RequestMapping("/OperationLog"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/OperationLog/{动作名}。</para>
/// <para>Java 侧这两个接口都不带 @OperationLog 注解, 也就是查询本身会被记成操作日志。</para>
/// </summary>
[Tags("操作日志管理")]
public sealed class OperationLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public OperationLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询操作日志分页列表
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询操作日志分页列表")]
    [Permission("System_OperationLog_View")]
    [HttpGet]
    public Task<PagedResultDto<OperationLogDto>> Query([FromQuery] GetPageOperationLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询操作日志详情
    /// </summary>
    /// <param name="id">操作日志Id</param>
    /// <returns>操作日志(含大字段原值)</returns>
    [EndpointSummary("按Id查询操作日志详情")]
    [Permission("System_OperationLog_View")]
    [HttpGet]
    public Task<OperationLogDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetOperationLogByIdQuery(id));
    }
}

