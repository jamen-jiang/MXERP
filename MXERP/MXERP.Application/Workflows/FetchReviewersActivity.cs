using System.Collections.Generic;
using Elsa.Extensions;
using Elsa.Workflows;
using MXERP.Application.Works.Commands;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Workflows;

/// <summary>
/// 获取审核人(对应 Java FetchReviewersDelegate)
/// </summary>
/// <remarks>
/// 申请人 + 部门 -> 直接上级; 找不到时回退为申请人本人。
/// 同时建立 Work 记录, 后续 Check 节点只负责回写当前任务和候选人。
/// </remarks>
public sealed class FetchReviewersActivity : Activity
{
    /// <inheritdoc />
    protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        long applicantId = ApprovalInput.GetInt64(context, "applicantId");
        if (applicantId <= 0)
        {
            throw new UserFriendlyException("用户Id不能为空!");
        }

        long departmentId = ApprovalInput.GetInt64(context, "departmentId");
        long? departmentFilter = departmentId > 0 ? departmentId : null;

        ISupervisorFinder supervisorFinder = context.GetRequiredService<ISupervisorFinder>();
        List<long> reviewers = await supervisorFinder.FindSupervisorsAsync(applicantId, departmentFilter, context.CancellationToken);
        if (reviewers.Count == 0)
        {
            reviewers = [applicantId];
        }

        context.ExpressionExecutionContext.SetVariable<string>("reviewers", string.Join(",", reviewers));
        context.ExpressionExecutionContext.SetVariable<long>("applicantId", applicantId);
        if (departmentId > 0)
        {
            context.ExpressionExecutionContext.SetVariable<long>("departmentId", departmentId);
        }

        string businessType = ApprovalInput.GetString(context, "businessType");
        if (string.IsNullOrWhiteSpace(businessType))
        {
            throw new UserFriendlyException("业务类型不能为空!");
        }

        string workName = ApprovalInput.GetString(context, "workName");
        if (string.IsNullOrWhiteSpace(workName))
        {
            workName = businessType + "审批";
        }

        ICommandBus commandBus = context.GetRequiredService<ICommandBus>();
        await commandBus.SendAsync(
            new AddWorkCommand(
                context.WorkflowExecutionContext.Id,
                workName,
                businessType,
                ApprovalInput.GetInt64(context, "businessId"),
                ApprovalInput.GetString(context, "businessNumber")),
            context.CancellationToken);
        await context.CompleteActivityAsync();
    }
}
