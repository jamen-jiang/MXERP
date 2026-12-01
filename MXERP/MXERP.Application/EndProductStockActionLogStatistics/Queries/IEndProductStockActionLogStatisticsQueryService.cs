using MXERP.Application.Common.Contracts;
using Snow.Application.Dtos;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 成品出入库记录统计查询服务
/// </summary>
public interface IEndProductStockActionLogStatisticsQueryService
{
    /// <summary>
    /// 分页查询成品出入库记录统计列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<EndProductStockActionLogStatisticsDto>> GetPageAsync(GetPageEndProductStockActionLogStatisticsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询导出用的 sheet 数据(每个分类一份)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>sheet 数据列表, 顺序与分类枚举一致</returns>
    Task<List<EndProductStockActionLogStatisticsExportSheet>> GetExportSheetsAsync(ExportFixedEndProductStockActionLogStatisticsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取成品出入库统计 SKU 明细(钻取)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 明细列表</returns>
    Task<List<SkuInfoDto>> GetSkuInfosAsync(GetEndProductStockActionLogStatisticsSkuInfosQuery query, CancellationToken cancellationToken = default);
}
