namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次跟踪
/// </summary>
public sealed class LeaveStockBatchTrackingDto
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }
    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; set; }
    /// <summary>
    /// 出部门Id
    /// </summary>
    public long OutDepartmentId { get; set; }
    /// <summary>
    /// 出部门名称
    /// </summary>
    public string OutDepartmentName { get; set; } = string.Empty;
    /// <summary>
    /// 入部门Id
    /// </summary>
    public long InDepartmentId { get; set; }
    /// <summary>
    /// 入部门名称
    /// </summary>
    public string InDepartmentName { get; set; } = string.Empty;
    /// <summary>
    /// 工序Id(可空)
    /// </summary>
    public long? WorkStepId { get; set; }
    /// <summary>
    /// 工序名称(可空)
    /// </summary>
    public string? WorkStepName { get; set; }
    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; set; }
    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; set; }
    /// <summary>
    /// 员工名称
    /// </summary>
    public string EmployeeName { get; set; } = string.Empty;
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreationTime { get; set; }
}
