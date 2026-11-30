using Snow.Application.Dtos;

namespace MXERP.Application.SystemLogs.Queries;

/// <summary>
/// 系统日志查询服务(对应 Java 的 SystemLogQueryService)
/// </summary>
public interface ISystemLogQueryService
{
    /// <summary>
    /// 分页查询系统日志
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SystemLogDto>> GetPageAsync(GetPageSystemLogsQuery query, CancellationToken cancellationToken = default);
}
