using Snow.Application.Dtos;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 外部散镜订单跟踪响应: 与 Java 侧 ExternalRetailOrderTrackingResponse 字段一致
/// </summary>
/// <remarks>
/// Java 的 createdOn 对应实体基类的 CreationTime; Java BaseResponse 的
/// createdBy/createdByName/updatedBy/updatedByName/updatedOn 对应
/// CreatorId/Creator/LastModifierId/LastModifier/LastModificationTime。
/// </remarks>
public sealed class ExternalRetailOrderTrackingDto : CreationAuditedEntityDto
{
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
    /// 工序名称
    /// </summary>
    public string WorkStepName { get; set; } = string.Empty;

    /// <summary>
    /// 原因(可空)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 外部散镜订单号
    /// </summary>
    public string ExternalRetailOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 员工Id
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// 员工姓名
    /// </summary>
    public string EmployeeName { get; set; } = string.Empty;
}
