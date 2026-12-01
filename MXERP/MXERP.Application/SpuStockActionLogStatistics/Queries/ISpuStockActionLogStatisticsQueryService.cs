using MXERP.Application.Common.Contracts;
using Snow.Application.Dtos;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 出入库统计查询服务
/// </summary>
public interface ISpuStockActionLogStatisticsQueryService
{
    /// <summary>
    /// 分页查询出入库统计列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SpuStockActionLogStatisticsDto>> GetPageAsync(GetPageSpuStockActionLogStatisticsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取出入库统计 SKU 明细(钻取)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 明细列表</returns>
    Task<List<SkuInfoDto>> GetSkuInfosAsync(GetSpuStockActionLogStatisticsSkuInfosQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询导出明细的 sheet 数据(每个仓库一份)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>sheet 数据列表</returns>
    Task<List<SpuStockActionLogStatisticsExportSheet>> GetDetailSheetsAsync(ExportSpuStockActionLogStatisticsDetailQuery query, CancellationToken cancellationToken = default);
}
