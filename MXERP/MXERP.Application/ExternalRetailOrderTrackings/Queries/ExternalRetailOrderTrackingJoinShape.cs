using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using MXERP.Domain.ExternalRetailOrderTrackings;
using MXERP.Domain.RetailOrderWorkSteps;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 外部散镜订单跟踪查询的中间形状: 跟踪左连接出部门/入部门/工序/员工
/// <para>对应 Java 侧 ExternalRetailOrderTrackingQueryMapper.xml: 出部门与入部门各 LEFT JOIN 一次 Department。</para>
/// </summary>
public sealed class ExternalRetailOrderTrackingJoinShape
{
    /// <summary>
    /// 订单跟踪
    /// </summary>
    public ExternalRetailOrderTracking Tracking { get; set; } = null!;

    /// <summary>
    /// 出部门(可空)
    /// </summary>
    public Department? OutDepartment { get; set; }

    /// <summary>
    /// 入部门(可空)
    /// </summary>
    public Department? InDepartment { get; set; }

    /// <summary>
    /// 工序(可空)
    /// </summary>
    public RetailOrderWorkStep? WorkStep { get; set; }

    /// <summary>
    /// 员工(可空)
    /// </summary>
    public Employee? Employee { get; set; }
}
