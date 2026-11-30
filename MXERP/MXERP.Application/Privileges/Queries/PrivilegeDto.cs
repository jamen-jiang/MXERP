namespace MXERP.Application.Privileges.Queries;

/// <summary>
/// 权限响应(对应 Java 的 PrivilegeResponse)
/// </summary>
public sealed class PrivilegeDto
{
    /// <summary>
    /// 权限对象
    /// </summary>
    public string Master { get; set; } = string.Empty;

    /// <summary>
    /// 权限对象值
    /// </summary>
    public long MasterValue { get; set; }

    /// <summary>
    /// 权限通道
    /// </summary>
    public string Access { get; set; } = string.Empty;

    /// <summary>
    /// 权限通道值
    /// </summary>
    public long AccessValue { get; set; }

    /// <summary>
    /// 操作
    /// </summary>
    public int Operation { get; set; }
}
