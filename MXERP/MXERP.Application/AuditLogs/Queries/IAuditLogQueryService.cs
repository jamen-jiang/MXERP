namespace MXERP.Application.AuditLogs.Queries;

/// <summary>
/// 审计日志查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 AuditLogQueryMapper 里被各业务 mapper 复用的按聚合查询。
/// </remarks>
public interface IAuditLogQueryService
{
    /// <summary>
    /// 按聚合根查询审计日志, 按创建时间倒序
    /// </summary>
    /// <param name="aggregateType">聚合根类型名</param>
    /// <param name="aggregateId">聚合根Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审计日志列表</returns>
    Task<List<AuditLogDto>> GetListByAggregateAsync(string aggregateType, long aggregateId, CancellationToken cancellationToken = default);
}
