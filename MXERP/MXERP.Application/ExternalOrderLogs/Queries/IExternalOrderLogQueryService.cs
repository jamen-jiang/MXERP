using Snow.Application.Dtos;

namespace MXERP.Application.ExternalOrderLogs.Queries;

/// <summary>
/// 外部订单日志查询服务(对应 Java 的 ExternalOrderLogQueryService)
/// </summary>
public interface IExternalOrderLogQueryService
{
    /// <summary>
    /// 分页查询外部订单日志
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExternalOrderLogDto>> GetPageAsync(GetPageExternalOrderLogsQuery query, CancellationToken cancellationToken = default);
}
