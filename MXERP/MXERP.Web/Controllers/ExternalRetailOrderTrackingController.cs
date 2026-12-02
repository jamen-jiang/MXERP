using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.ExternalRetailOrderTrackings.Commands;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 外部散镜订单跟踪管理
/// </summary>
[Tags("外部散镜订单跟踪管理")]
public sealed class ExternalRetailOrderTrackingController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public ExternalRetailOrderTrackingController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询外部散镜订单跟踪分页列表
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("外部散镜订单跟踪分页列表")]
    [Permission("System_ExternalRetailOrderTracking_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<ExternalRetailOrderTrackingDto>> Query([FromQuery] GetPageExternalRetailOrderTrackingsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 添加外部散镜订单跟踪
    /// </summary>
    /// <param name="command">添加命令</param>
    [OperationResult]
    [EndpointSummary("外部散镜订单跟踪添加")]
    [Permission("System_ExternalRetailOrderTracking_Add")]
    [HttpPost]
    [OperationLog]
    public Task Add([FromBody] AddExternalRetailOrderTrackingCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出最新时间外部散镜订单跟踪
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出最新时间外部散镜订单跟踪")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> LastDateExport()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportLastDateExternalRetailOrderTrackingQuery());
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }
}
