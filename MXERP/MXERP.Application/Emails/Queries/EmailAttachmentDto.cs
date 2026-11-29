namespace MXERP.Application.Emails.Queries;

/// <summary>
/// 邮件附件响应: 与 Java 侧 EmailAttachmentResponse 字段一致
/// <para>只返回附件名与所属邮件Id, 不带附件内容(Java 的 ResultMap 也只映射这两列)。</para>
/// </summary>
public sealed class EmailAttachmentDto
{
    /// <summary>
    /// 邮件Id
    /// </summary>
    public long? EmailId { get; set; }

    /// <summary>
    /// 附件名
    /// </summary>
    public string FileName { get; set; } = string.Empty;
}
