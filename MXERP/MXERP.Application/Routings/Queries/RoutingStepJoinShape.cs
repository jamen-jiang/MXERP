using MXERP.Domain.Departments;
using RoutingStepEntity = MXERP.Domain.Routings.RoutingStep;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 路线工序行查询的中间形状: 工序行左连接工序, 再左连接工序所属部门
/// </summary>
/// <remarks>
/// 对应 Java RoutingStepQueryMapper.xml 的
/// LEFT JOIN WorkStep ws ON rs.WorkStepId = ws.Id AND ws.IsDeleted = 0
/// LEFT JOIN Department d ON ws.DepartmentId = d.Id AND d.IsDeleted = 0。
/// </remarks>
public sealed class RoutingStepJoinShape
{
    /// <summary>
    /// 工序行
    /// </summary>
    public RoutingStepEntity RoutingStep { get; set; } = null!;

    /// <summary>
    /// 工序(可空)
    /// </summary>
    public WorkStepEntity? WorkStep { get; set; }

    /// <summary>
    /// 工序所属部门(可空)
    /// </summary>
    public Department? Department { get; set; }
}
