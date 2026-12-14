using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Common.Responses;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 出入库统计管理
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogStatisticsController。
/// </remarks>
[Tags("出入库统计管理")]
public sealed class SpuStockActionLogStatisticsController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public SpuStockActionLogStatisticsController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 出入库统计分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("出入库统计分页查询")]
    [Permission("System_SpuStockActionLogStatistics_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SpuStockActionLogStatisticsDto>> Query([FromQuery] GetPageSpuStockActionLogStatisticsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取出入库统计 Sku 明细(钻取)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Sku 明细</returns>
    [EndpointSummary("获取出入库统计 Sku 明细")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<SkuInfoDto>> GetSkuInfos([FromQuery] GetSpuStockActionLogStatisticsSkuInfosQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 导出出入库记录项统计报表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出出入库记录项统计报表")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportDetail([FromBody] ExportSpuStockActionLogStatisticsDetailQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
