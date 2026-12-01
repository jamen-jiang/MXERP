namespace MXERP.Application.Config;

/// <summary>
/// 邮件发送配置(对应 Java 侧 EmailSendConfig)
/// </summary>
/// <remarks>
/// 绑定 appsettings 的 EmailSend 节; Java 侧前缀是 mxerp.email-send, 这里随 MXERP 节点平级单独一节, 避免与 MXERPOptions 混在一起。
/// </remarks>
public sealed class EmailSendOptions
{
    /// <summary>
    /// 成品出入库记录统计邮件配置
    /// </summary>
    public EmailSendItemOptions EndProductStockActionLogStatisticsEmailConfig { get; set; } = new();

    /// <summary>
    /// 半成品出入库记录统计邮件配置
    /// </summary>
    public EmailSendItemOptions SemiProductStockActionLogStatisticsEmailConfig { get; set; } = new();
}

/// <summary>
/// 单封邮件的配置(对应 Java 侧 EmailSendConfig.EmailItem)
/// </summary>
public sealed class EmailSendItemOptions
{
    /// <summary>
    /// 收件人(多个用分号分隔)
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    /// 抄送(多个用分号分隔)
    /// </summary>
    public string Cc { get; set; } = string.Empty;

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 正文(HTML, 支持 Scriban 模板变量, 如 {{ currentDate }})
    /// </summary>
    public string Content { get; set; } = string.Empty;
}
