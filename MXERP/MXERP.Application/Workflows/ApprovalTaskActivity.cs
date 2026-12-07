using System;
using System.Globalization;
using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using MXERP.Application.Works.Commands;
using MXERP.Domain.Works;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Workflows;

/// <summary>
/// 人工审批活动: 对应 Java ApprovalTaskListener 的 create/complete 两个事件
/// </summary>
/// <remarks>
/// <para>create: 从流程变量取候选人, 写回 Work 的当前任务和分配人, 然后登记书签挂起。</para>
/// <para>complete: 校验操作人是否在候选人中, 写回 actualReviewerId / actualApproverId 和通过标记, 记录 WorkLog。</para>
/// </remarks>
public sealed class ApprovalTaskActivity : Activity
{
    /// <summary>
    /// 节点标识(同时作为书签名, Check / Approve)
    /// </summary>
    public Input<string> TaskName { get; set; } = default!;

    /// <summary>
    /// 候选人所在流程变量名(reviewers / approvers)
    /// </summary>
    public Input<string> CandidateUsersVariable { get; set; } = new Input<string>("reviewers");

    /// <inheritdoc />
    protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        string taskName = context.Get(TaskName) ?? throw new UserFriendlyException("审批任务名称不能为空!");
        string variableName = context.Get(CandidateUsersVariable) ?? throw new UserFriendlyException("候选人变量名不能为空!");
        string candidates = context.GetVariable<string>(variableName) ?? string.Empty;

        if (string.IsNullOrWhiteSpace(candidates))
        {
            throw new UserFriendlyException("审批任务" + taskName + "没有候选人!");
        }

        // 对应 Java ApprovalTaskListener.onTaskCreated: 更新 Work 的当前任务 + 候选人
        ICommandBus commandBus = context.GetRequiredService<ICommandBus>();
        await commandBus.SendAsync(
            new ChangeCurrentTaskWorkCommand(
                context.WorkflowExecutionContext.Id,
                taskName,
                candidates),
            context.CancellationToken);

        context.CreateBookmark(new CreateBookmarkArgs
        {
            BookmarkName = taskName,
            AutoBurn = true,
            IncludeActivityInstanceId = false,
            Callback = ResumeAsync,
        });
    }

    /// <summary>
    /// 书签恢复回调: 对应 Java ApprovalTaskListener.onTaskCompleted
    /// </summary>
    /// <param name="context">活动执行上下文</param>
    private static async ValueTask ResumeAsync(ActivityExecutionContext context)
    {
        ApprovalTaskActivity activity = (ApprovalTaskActivity)context.Activity;
        string taskName = context.Get(activity.TaskName) ?? throw new UserFriendlyException("审批任务名称不能为空!");
        string variableName = context.Get(activity.CandidateUsersVariable) ?? throw new UserFriendlyException("候选人变量名不能为空!");
        string candidates = context.GetVariable<string>(variableName) ?? string.Empty;

        long userId = ApprovalInput.GetInt64(context, "userId");
        string userName = ApprovalInput.GetString(context, "userName");
        string status = ApprovalInput.GetString(context, "status");
        string? remark = ApprovalInput.GetNullableString(context, "remark");

        // 对应 Java AuthorizationStep: 只有候选人可以处理
        if (!IsCandidate(candidates, userId))
        {
            throw new UserFriendlyException("用户 " + userId + " 不在 " + taskName + " 的待办列表中，无权操作");
        }

        if (status is not (nameof(UserTaskStatusEnum.Approve) or nameof(UserTaskStatusEnum.Refuse)))
        {
            throw new UserFriendlyException("未知的操作结果：" + status);
        }

        bool passed = status == nameof(UserTaskStatusEnum.Approve);

        // 对应 Java CaptureEventDataStep: 写回流程变量
        if (taskName == nameof(TaskEnum.Check))
        {
            context.ExpressionExecutionContext.SetVariable<string>("actualReviewerId", userId.ToString(CultureInfo.InvariantCulture));
            context.ExpressionExecutionContext.SetVariable<bool>("isReviewPassed", passed);
        }
        else if (taskName == nameof(TaskEnum.Approve))
        {
            context.ExpressionExecutionContext.SetVariable<string>("actualApproverId", userId.ToString(CultureInfo.InvariantCulture));
            context.ExpressionExecutionContext.SetVariable<bool>("isApprovePassed", passed);
        }
        else
        {
            throw new UserFriendlyException("未知的审批任务：" + taskName);
        }

        // 对应 Java LogStep: 记录日志; Work.AddLog 会清空当前任务, 后续节点会重新写入
        ICommandBus commandBus = context.GetRequiredService<ICommandBus>();
        await commandBus.SendAsync(
            new AddWorkLogCommand(
                context.WorkflowExecutionContext.Id,
                taskName,
                userId,
                userName,
                status,
                remark),
            context.CancellationToken);

        await context.CompleteActivityAsync();
    }

    /// <summary>
    /// 判断用户是否在逗号分隔的候选人列表中
    /// </summary>
    /// <param name="candidates">候选人列表</param>
    /// <param name="userId">用户Id</param>
    /// <returns>true 表示是候选人</returns>
    private static bool IsCandidate(string candidates, long userId)
    {
        if (string.IsNullOrWhiteSpace(candidates))
        {
            return false;
        }

        string userIdText = userId.ToString(CultureInfo.InvariantCulture);
        foreach (string part in candidates.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (string.Equals(part, userIdText, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
