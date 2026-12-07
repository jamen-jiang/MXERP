using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Models;
using MXERP.Domain.Works;

namespace MXERP.Application.Workflows;

/// <summary>
/// 申购单审批流程(代码方式定义, 流程定义标识就是类名 PurchaseRequisitionApproval)
/// </summary>
/// <remarks>
/// 与 Java Flowable 的 PurchaseRequisitionApproval 对齐:
/// <list type="number">
/// <item>获取审核人(申请人的直接上级);</item>
/// <item>Check 审核(或签, 候选人=reviewers);</item>
/// <item>审核通过后获取批准人(实际审核人的直接上级);</item>
/// <item>Approve 批准(或签, 候选人=approvers);</item>
/// <item>任一步拒绝或最终通过都结束 Work。</item>
/// </list>
/// </remarks>
public sealed class PurchaseRequisitionApproval : WorkflowBase
{
    /// <inheritdoc />
    protected override void Build(IWorkflowBuilder builder)
    {
        // 声明为工作流变量, 否则活动里 SetVariable 的动态变量不会随书签挂起一起持久化, 恢复后取不到候选人/审批标记
        builder.WithVariable<string>("reviewers", string.Empty);
        builder.WithVariable<string>("approvers", string.Empty);
        builder.WithVariable<long>("applicantId", 0L);
        builder.WithVariable<long>("departmentId", 0L);
        builder.WithVariable<string>("actualReviewerId", string.Empty);
        builder.WithVariable<string>("actualApproverId", string.Empty);
        builder.WithVariable<bool>("isReviewPassed", false);
        builder.WithVariable<bool>("isApprovePassed", false);

        builder.Root = new Sequence
        {
            Activities =
            {
                new FetchReviewersActivity(),

                new ApprovalTaskActivity
                {
                    TaskName = new Input<string>(nameof(TaskEnum.Check)),
                    CandidateUsersVariable = new Input<string>("reviewers"),
                },

                new If(context => context.GetVariable<bool>("isReviewPassed"))
                {
                    Then = new Sequence
                    {
                        Activities =
                        {
                            new FetchApproversActivity(),

                            new ApprovalTaskActivity
                            {
                                TaskName = new Input<string>(nameof(TaskEnum.Approve)),
                                CandidateUsersVariable = new Input<string>("approvers"),
                            },

                            new If(context => context.GetVariable<bool>("isApprovePassed"))
                            {
                                Then = new FinishWorkActivity(),
                                Else = new FinishWorkActivity(),
                            },
                        },
                    },
                    Else = new FinishWorkActivity(),
                },
            },
        };
    }
}
