using Snow.Application.Dtos;

namespace MXERP.Application.AuditLogs.Queries;

/// <summary>
/// 审计日志响应
/// </summary>
/// <remarks>
/// 对应 Java 侧 AuditLogResponse(extends BaseResponse, 只有创建审计字段)。
/// </remarks>
public sealed class AuditLogDto : CreationAuditedEntityDto
{
    /// <summary>
    /// 实体类型
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// 实体Id
    /// </summary>
    public long EntityId { get; set; }

    /// <summary>
    /// 动作
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
