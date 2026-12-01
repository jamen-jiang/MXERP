namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 申购单工作流
/// </summary>
/// <remarks>
/// 对应 Java 侧 WorkResponse; .NET 侧暂无通用 Works 应用层包, 这里只保留申购单需要的字段。
/// </remarks>
public sealed class PurchaseRequisitionOrderWorkDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; set; } = string.Empty;

    /// <summary>
    /// 名称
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
    /// 业务单号
    /// </summary>
    public string BusinessNumber { get; set; } = string.Empty;

    /// <summary>
    /// 当前任务（可空）
    /// </summary>
    public string? CurrentTask { get; set; }

    /// <summary>
    /// 当前任务指派人（可空）
    /// </summary>
    public string? CurrentTaskAssigner { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 完成时间（可空）
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 任务日志列表
    /// </summary>
    public List<PurchaseRequisitionOrderWorkLogDto> WorkLogs { get; set; } = [];
}

/// <summary>
/// 申购单工作流任务日志
/// </summary>
/// <remarks>
/// 对应 Java 侧 WorkLogResponse。
/// </remarks>
public sealed class PurchaseRequisitionOrderWorkLogDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工作流Id（可空）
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
    public string Handler { get; set; } = string.Empty;

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 备注（可空）
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 处理时间（可空）
    /// </summary>
    public DateTime? HandledTime { get; set; }
}
