using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Domain.AuditLogs;
using Snow.Domain.Repositories;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.AuditLogs;

/// <summary>
/// 审计日志查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 AuditLogQueryMapper 的按聚合查询(EntityType + EntityId, 按创建时间倒序)。
/// </remarks>
[ScopedService]
public sealed class AuditLogQueryService : IAuditLogQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public AuditLogQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<AuditLogDto>> GetListByAggregateAsync(string aggregateType, long aggregateId, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLog
            .Where(x => x.EntityType == aggregateType && x.EntityId == aggregateId)
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AuditLogDto>()
            .ToListAsync(cancellationToken);
    }
}