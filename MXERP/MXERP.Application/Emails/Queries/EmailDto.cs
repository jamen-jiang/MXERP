using Snow.Application.Dtos;

namespace MXERP.Application.Emails.Queries;

/// <summary>
/// 邮件响应: 与 Java 侧 EmailResponse 字段一致(继承 BaseResponse, 带审计字段)
/// </summary>
public sealed class EmailDto : AuditedEntityDto
{
    /// <summary>
    /// 收件人
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    /// 抄送人(可空)
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 内容
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 发送人邮箱
    /// </summary>
    public string From { get; set; } = string.Empty;

    /// <summary>
    /// 发送人名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 错误信息(可空)
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 异常信息(可空): 对应 Java 的 exception 字段与库里的 Exception 列
    /// </summary>
    public string? Exception { get; set; }

    /// <summary>
    /// 发送时间(可空)
    /// </summary>
    public DateTime? SendedTime { get; set; }

    /// <summary>
    /// 附件列表
    /// </summary>
    public List<EmailAttachmentDto> EmailAttachments { get; set; } = [];
}
