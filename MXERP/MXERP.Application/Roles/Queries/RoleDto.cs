using Snow.Application.Dtos;

namespace MXERP.Application.Roles.Queries;

/// <summary>
/// 角色响应: 与 Java 侧 RoleResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// </summary>
public sealed class RoleDto : AuditedEntityDto
{
    /// <summary>
    /// 角色名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
