using Snow.Application.Dtos;

namespace MXERP.Application.SpuStockActionLogs.Queries;

/// <summary>
/// 产品出入库记录查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogQueryService。
/// </remarks>
public interface ISpuStockActionLogQueryService
{
    /// <summary>
    /// 产品出入库记录分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SpuStockActionLogDto>> GetPageAsync(GetPageSpuStockActionLogsQuery query, CancellationToken cancellationToken = default);
}
