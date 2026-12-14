using MXERP.Domain.AuditLogs;
using Snow.DependencyInjection;
using Snow.EventBus;

namespace MXERP.Application.AuditLogs.Events;

/// <summary>
/// 审计日志事件处理器: 聚合根发出 AddAuditLogEvent 时落一条审计记录
/// </summary>
/// <remarks>
/// 对应 Java 侧 AuditLogEventHandler。
/// 实体类型取聚合根的类型名(Java 用 getClass().getSimpleName()), 所以两边都是 Brand/TaxRate 这种短名。
/// 事件由 SnowDbContext 在写库之后派发, 这里必须显式落库。
/// </remarks>
[TransientService]
public sealed class AuditLogEventHandler : IEventHandler<AddAuditLogEvent>
{
    private readonly IAuditLogRepository _auditLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="auditLogRepository">审计日志仓储</param>
    public AuditLogEventHandler(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddAuditLogEvent @event, CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog(
            @event.AggregateRoot.GetType().Name,
            @event.AggregateRoot.Id,
            @event.Action,
            @event.Remark
        );

        await _auditLogRepository.InsertAsync(auditLog, autoSave: true, cancellationToken);
    }
}
