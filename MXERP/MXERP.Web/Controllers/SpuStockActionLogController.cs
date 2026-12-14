using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.StockActionLogs.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 产品出入库记录
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogController: 分页查询 + 按单据取明细(GetSkuInfos, 无权限校验)。
/// </remarks>
[Tags("产品出入库记录")]
public sealed class SpuStockActionLogController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public SpuStockActionLogController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 产品出入库记录分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("产品出入库记录分页查询")]
    [Permission("System_SpuStockActionLog_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SpuStockActionLogDto>> Query([FromQuery] GetPageSpuStockActionLogsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按单据取产品出入库明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>明细列表</returns>
    [EndpointSummary("按单据取产品出入库明细")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<StockActionLogDto>> GetSkuInfos([FromQuery] GetSpuStockActionLogSkuInfosQuery query)
    {
        return _queryBus.QueryAsync(query);
    }
}
