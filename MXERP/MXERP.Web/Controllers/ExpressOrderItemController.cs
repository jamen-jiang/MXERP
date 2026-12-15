using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.ExpressOrders.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 快递单项管理: 路由与参数形状对齐 Java 侧 ExpressOrderItemController(@RequestMapping("/ExpressOrderItem"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/ExpressOrderItem/{动作名}。</para>
/// </summary>
[Tags("快递单项管理")]
public sealed class ExpressOrderItemController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public ExpressOrderItemController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize 与各可选过滤)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("快递单项分页列表")]
    [Permission("System_ExpressOrderItem_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<ExpressOrderItemQueryDto>> Query([FromQuery] GetPageExpressOrderItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
