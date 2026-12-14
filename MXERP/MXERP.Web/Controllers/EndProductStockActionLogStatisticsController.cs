using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Dtos;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Common.Responses;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 成品出入库记录统计管理
/// </summary>
/// <remarks>
/// 对应 Java 侧 EndProductStockActionLogStatisticsController。
/// </remarks>
[Tags("成品出入库记录统计管理")]
public sealed class EndProductStockActionLogStatisticsController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public EndProductStockActionLogStatisticsController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 成品出入库记录统计分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("成品出入库记录统计分页查询")]
    [Permission("System_EndProductStockActionLogStatistics_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<EndProductStockActionLogStatisticsDto>> Query([FromQuery] GetPageEndProductStockActionLogStatisticsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取指定成品/度数类型的 Sku 明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Sku 明细</returns>
    [EndpointSummary("获取成品出入库统计 Sku 明细")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<SkuInfoDto>> GetSkuInfos([FromQuery] GetEndProductStockActionLogStatisticsSkuInfosQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 导出固定格式的成品出入库记录统计
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出指定成品出入库记录统计")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportFixedEndProductStockActionLogStatistics([FromBody] ExportFixedEndProductStockActionLogStatisticsQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        return Download(file);
    }
}
