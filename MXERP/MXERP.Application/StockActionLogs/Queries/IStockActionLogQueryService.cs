using MXERP.Application.SpuStockActionLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.StockActionLogs.Queries;

/// <summary>
/// 出入库记录查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 StockActionLogQueryService。
/// </remarks>
public interface IStockActionLogQueryService
{
    /// <summary>
    /// 按单据查询出入库记录明细(不分页)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出入库记录列表</returns>
    Task<List<StockActionLogDto>> GetListAsync(GetSpuStockActionLogSkuInfosQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 出入库记录分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<StockActionLogDto>> GetPageAsync(GetPageStockActionLogsQuery query, CancellationToken cancellationToken = default);
}
