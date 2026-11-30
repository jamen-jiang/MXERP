using MXERP.Domain.Departments;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 工作步骤查询的中间形状: 工作步骤左连接所属部门, 再自连接同部门内的上一个/下一个步骤
/// <para>对应 Java 侧 WorkStepQueryMapper.xml: Department 左连接一次, WorkStep 自连接两次
/// (pw.[Sequence] = w.[Sequence] - 1 与 nw.[Sequence] = w.[Sequence] + 1)。</para>
/// </summary>
public sealed class WorkStepJoinShape
{
    /// <summary>
    /// 工作步骤
    /// </summary>
    public WorkStepEntity WorkStep { get; set; } = null!;

    /// <summary>
    /// 所属部门(可空)
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 上一个工作步骤(可空)
    /// </summary>
    public WorkStepEntity? PrevWorkStep { get; set; }

    /// <summary>
    /// 下一个工作步骤(可空)
    /// </summary>
    public WorkStepEntity? NextWorkStep { get; set; }
}
