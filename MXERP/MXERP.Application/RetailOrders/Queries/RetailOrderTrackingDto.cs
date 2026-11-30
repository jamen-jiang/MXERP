using Snow.Application.Dtos;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 散镜订单跟踪响应: 与 Java 侧 RetailOrderTrackingResponse 字段一致
/// </summary>
public sealed class RetailOrderTrackingDto : EntityDto
{
    /// <summary>
    /// 出部门Id(可空)
    /// </summary>
    public long? OutDepartmentId { get; set; }

    /// <summary>
    /// 出部门名称(可空)
    /// </summary>
    public string? OutDepartmentName { get; set; }

    /// <summary>
    /// 入部门Id(可空)
    /// </summary>
    public long? InDepartmentId { get; set; }

    /// <summary>
    /// 入部门名称(可空)
    /// </summary>
    public string? InDepartmentName { get; set; }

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
    /// 创建时间
    /// </summary>
    public DateTime CreationTime { get; set; }

    /// <summary>
    /// 操作员工Id(可空)
    /// </summary>
    public long? EmployeeId { get; set; }

    /// <summary>
    /// 操作员工(可空)
    /// </summary>
    public string? EmployeeName { get; set; }
}
