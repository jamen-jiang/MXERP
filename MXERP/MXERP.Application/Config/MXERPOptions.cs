namespace MXERP.Application.Config;

/// <summary>
/// 业务配置(对应 Java 侧 MXERPConfig, 绑定 appsettings 的 MXERP 节)
/// </summary>
public sealed class MXERPOptions
{
    /// <summary>
    /// 配置节名
    /// </summary>
    public const string SectionName = "MXERP";

    /// <summary>
    /// 客户票号补充数字(生成票号时叠加的基数)
    /// </summary>
    public int CustomerInvoiceTitlePadNumber { get; set; } = 200000;

    /// <summary>
    /// 默认角色Id
    /// </summary>
    public long DefaultRoleId { get; set; }

    /// <summary>
    /// 管理员用户Id
    /// </summary>
    public long AdminId { get; set; }

    /// <summary>
    /// 附件访问地址前缀
    /// </summary>
    public string AttachmentUrl { get; set; } = string.Empty;
}
