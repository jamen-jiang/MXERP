using System.Collections.Generic;
using System.Globalization;
using Elsa.Extensions;
using Elsa.Workflows;
using Snow.Exceptions;

namespace MXERP.Application.Workflows;

/// <summary>
/// 获取批准人(对应 Java FetchApproversDelegate)
/// </summary>
/// <remarks>
/// 实际审核人 + 部门 -> 直接上级; 找不到时回退为实际审核人本人。
/// </remarks>
public sealed class FetchApproversActivity : Activity
{
    /// <inheritdoc />
    protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        string actualReviewerIdText = context.GetVariable<string>("actualReviewerId") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(actualReviewerIdText))
        {
            throw new UserFriendlyException("实际审核人为空，无法计算批准人!");
        }

        if (!long.TryParse(actualReviewerIdText, NumberStyles.Integer, CultureInfo.InvariantCulture, out long actualReviewerId))
        {
            throw new UserFriendlyException("实际审核人Id格式错误: " + actualReviewerIdText);
        }

        long departmentId = context.GetVariable<long>("departmentId");
        long? departmentFilter = departmentId > 0 ? departmentId : null;

        ISupervisorFinder supervisorFinder = context.GetRequiredService<ISupervisorFinder>();
        List<long> approvers = await supervisorFinder.FindSupervisorsAsync(actualReviewerId, departmentFilter, context.CancellationToken);
        if (approvers.Count == 0)
        {
            approvers = [actualReviewerId];
        }

        context.ExpressionExecutionContext.SetVariable<string>("approvers", string.Join(",", approvers));
        await context.CompleteActivityAsync();
    }
}
