using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Domain.AuditLogs;
using Snow.Domain.Repositories;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.AuditLogs;

/// <summary>
/// 审计日志查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 AuditLogQueryMapper 的按聚合查询(EntityType + EntityId, 按创建时间倒序)。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class AuditLogQueryService : IAuditLogQueryService
{
    private readonly IReadOnlyRepository<AuditLog> _auditLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="auditLogRepository">审计日志只读仓储</param>
    public AuditLogQueryService(IReadOnlyRepository<AuditLog> auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    /// <inheritdoc />
    public async Task<List<AuditLogDto>> GetListByAggregateAsync(string aggregateType, long aggregateId, CancellationToken cancellationToken = default)
    {
        IQueryable<AuditLog> queryable = await _auditLogRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.EntityType == aggregateType && x.EntityId == aggregateId)
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AuditLogDto>()
            .ToListAsync(cancellationToken);
    }
}
