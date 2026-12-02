namespace MXERP.Application.Works.Queries;

/// <summary>
/// 工作
/// </summary>
public sealed class WorkDto
{
    /// <summary>
    /// 工作Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; set; } = string.Empty;

    /// <summary>
    /// 工作名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// 业务Id
    /// </summary>
    public long BusinessId { get; set; }

    /// <summary>
    /// 业务编号
    /// </summary>
    public string BusinessNumber { get; set; } = string.Empty;

    /// <summary>
    /// 当前任务(可空)
    /// </summary>
    public string? CurrentTask { get; set; }

    /// <summary>
    /// 当前任务分配人(可空)
    /// </summary>
    public string? CurrentTaskAssigner { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 创建人Id
    /// </summary>
    public long CreatorId { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string Creator { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreationTime { get; set; }

    /// <summary>
    /// 修改人Id
    /// </summary>
    public long? LastModifierId { get; set; }

    /// <summary>
    /// 修改人
    /// </summary>
    public string? LastModifier { get; set; }

    /// <summary>
    /// 修改时间
    /// </summary>
    public DateTime? LastModificationTime { get; set; }

    /// <summary>
    /// 工作日志列表
    /// </summary>
    public List<WorkLogDto> WorkLogs { get; set; } = [];
}
