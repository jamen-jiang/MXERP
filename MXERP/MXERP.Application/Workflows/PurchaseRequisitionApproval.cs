using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Models;

namespace MXERP.Application.Workflows;

/// <summary>
/// 申购单审批流程(代码方式定义, 流程定义标识就是类名 PurchaseRequisitionApproval)
/// </summary>
/// <remarks>
/// <para>与 Java 侧 Flowable 的申购单流程对齐: 审核(Check) → 批准(Approve) 两个人工节点。</para>
/// <para>节点由 <see cref="ApprovalTaskActivity"/> 承载: 每个节点执行时挂起并登记同名书签, 审批人处理后按书签恢复。</para>
/// </remarks>
public sealed class PurchaseRequisitionApproval : WorkflowBase
{
    /// <inheritdoc />
    protected override void Build(IWorkflowBuilder builder)
    {
        builder.Root = new Sequence
        {
            Activities =
            {
                new ApprovalTaskActivity { TaskName = new Input<string>("Check") },
                new ApprovalTaskActivity { TaskName = new Input<string>("Approve") },
            },
        };
    }
}
