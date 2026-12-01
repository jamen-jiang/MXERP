using MXERP.Domain.Departments;
using RetailOrderWorkStepEntity = MXERP.Domain.RetailOrderWorkSteps.RetailOrderWorkStep;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 散镜订单工作步骤查询的中间形状: 工作步骤左连接所属部门, 再自连接同部门内的上一个/下一个步骤
/// <para>对应 Java 侧 RetailOrderWorkStepQueryMapper.xml: Department 左连接一次, RetailOrderWorkStep 自连接两次
/// (pw.[Sequence] = w.[Sequence] - 1 与 nw.[Sequence] = w.[Sequence] + 1, 且都在同 DepartmentId 内)。</para>
/// </summary>
public sealed class RetailOrderWorkStepJoinShape
{
    /// <summary>
    /// 散镜订单工作步骤
    /// </summary>
    public RetailOrderWorkStepEntity RetailOrderWorkStep { get; set; } = null!;

    /// <summary>
    /// 所属部门(可空)
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 上一个步骤(可空)
    /// </summary>
    public RetailOrderWorkStepEntity? PrevWorkStep { get; set; }

    /// <summary>
    /// 下一个步骤(可空)
    /// </summary>
    public RetailOrderWorkStepEntity? NextWorkStep { get; set; }
}
