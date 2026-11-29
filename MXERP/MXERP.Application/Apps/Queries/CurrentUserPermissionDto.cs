namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 当前用户的权限: 与 Java 侧 CurrentUserPermissionResponse 字段一致
/// </summary>
public sealed class CurrentUserPermissionDto
{
    /// <summary>
    /// 可见应用列表(已排除资源类型)
    /// </summary>
    public List<AppDto> Apps { get; set; } = [];

    /// <summary>
    /// 权限标识集合
    /// </summary>
    public List<string> Licenses { get; set; } = [];
}
