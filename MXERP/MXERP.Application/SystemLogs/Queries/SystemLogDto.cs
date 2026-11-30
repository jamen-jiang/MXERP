namespace MXERP.Application.SystemLogs.Queries;

/// <summary>
/// 系统日志响应: 与 Java 侧 SystemLogResponse 字段一致
/// <para>Java 的这个类不继承 BaseResponse(没有审计字段), 所以这里也不继承 <c>AuditedEntityDto</c>, 只带主键。</para>
/// </summary>
public sealed class SystemLogDto
{
    /// <summary>
    /// 日志Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 级别(可空)
    /// </summary>
    public string? Level { get; set; }

    /// <summary>
    /// 错误信息(可空)
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// 消息模板(可空)
    /// </summary>
    public string? MessageTemplate { get; set; }

    /// <summary>
    /// 异常信息(可空)
    /// </summary>
    public string? Exception { get; set; }

    /// <summary>
    /// 属性(可空)
    /// </summary>
    public string? Properties { get; set; }

    /// <summary>
    /// 记录时间(可空)
    /// </summary>
    public DateTime? TimeStamp { get; set; }
}
