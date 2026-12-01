namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 外部出库单跟踪Dto(对应 Java ExternalLeaveStockOrderTrackingResponse)
/// </summary>
public sealed class ExternalLeaveStockOrderTrackingDto
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 外部出库单Id
    /// </summary>
    public long ExternalLeaveStockOrderId { get; set; }

    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 工序Id(可空)
    /// </summary>
    public long? WorkStepId { get; set; }

    /// <summary>
    /// 工序名称(可空)
    /// </summary>
    public string? WorkStepName { get; set; }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// 员工姓名
    /// </summary>
    public string? EmployeeName { get; set; }

    /// <summary>
    /// 员工部门Id
    /// </summary>
    public long OutDepartmentId { get; set; }

    /// <summary>
    /// 员工部门名称
    /// </summary>
    public string? OutDepartmentName { get; set; }

    /// <summary>
    /// 录入部门Id
    /// </summary>
    public long InDepartmentId { get; set; }

    /// <summary>
    /// 录入部门名称
    /// </summary>
    public string? InDepartmentName { get; set; }

    /// <summary>
    /// 录入时间(对应 Java createdOn)
    /// </summary>
    public DateTime CreationTime { get; set; }
}
