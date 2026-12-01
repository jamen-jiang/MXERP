namespace MXERP.Application.Works.Queries;

/// <summary>
/// 工作日志
/// </summary>
public sealed class WorkLogDto
{
    /// <summary>
    /// 工作日志Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工作Id
    /// </summary>
    public long? WorkId { get; set; }

    /// <summary>
    /// 任务名称
    /// </summary>
    public string TaskName { get; set; } = string.Empty;

    /// <summary>
    /// 处理人Id
    /// </summary>
    public long HandlerId { get; set; }

    /// <summary>
    /// 处理人名称
    /// </summary>
    public string HandlerName { get; set; } = string.Empty;

    /// <summary>
    /// 审批状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 处理时间
    /// </summary>
    public DateTime? HandledOn { get; set; }
}
