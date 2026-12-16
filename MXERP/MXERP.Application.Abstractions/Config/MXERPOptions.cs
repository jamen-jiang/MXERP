namespace MXERP.Application.Config;

/// <summary>
/// 业务配置(对应 Java 侧 MXERPConfig, 绑定 appsettings 的 MXERP 节)
/// </summary>
public sealed class MXERPOptions
{
    /// <summary>
    /// 客户票号补充数字(生成票号时叠加的基数)
    /// </summary>
    public int CustomerInvoiceTitlePadNumber { get; set; } = 200000;

    /// <summary>
    /// 默认角色Id
    /// </summary>
    public long DefaultRoleId { get; set; }

    /// <summary>
    /// 管理员角色Id
    /// </summary>
    public long AdminRoleId { get; set; }

    /// <summary>
    /// 附件访问地址前缀
    /// </summary>
    public string AttachmentUrl { get; set; } = string.Empty;

    /// <summary>
    /// 报表模板目录(相对程序基目录, 末尾保留分隔符)
    /// </summary>
    public string ReportPath { get; set; } = "wwwroot/Reports/";
}
