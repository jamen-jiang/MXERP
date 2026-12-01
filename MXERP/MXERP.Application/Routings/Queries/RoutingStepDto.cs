namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 路线工序行响应
/// </summary>
/// <remarks>
/// 对应 Java RoutingStepResponse; WorkStepCode / WorkStepName / DepartmentId / DepartmentName
/// 由 JOIN WorkStep / Department 带出。
/// </remarks>
public sealed class RoutingStepDto
{
    /// <summary>
    /// 工序行Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long? RoutingId { get; set; }

    /// <summary>
    /// 路线内顺序(相同值表示并行工序)
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 工序Id
    /// </summary>
    public long WorkStepId { get; set; }

    /// <summary>
    /// 工序代码(JOIN 带出)
    /// </summary>
    public string WorkStepCode { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称(JOIN 带出)
    /// </summary>
    public string WorkStepName { get; set; } = string.Empty;

    /// <summary>
    /// 工序所属部门Id(JOIN 带出)
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 工序所属部门名称(JOIN 带出)
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 是否必须
    /// </summary>
    public bool IsMust { get; set; }

    /// <summary>
    /// 工时定额(可空)
    /// </summary>
    public int? TimeInMins { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
