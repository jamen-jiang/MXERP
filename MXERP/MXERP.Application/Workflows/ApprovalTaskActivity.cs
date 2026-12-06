using Elsa.Workflows;
using Elsa.Workflows.Models;

namespace MXERP.Application.Workflows;

/// <summary>
/// 人工审批活动: 执行时按 <see cref="TaskName"/> 登记书签并挂起, 审批人处理后由书签恢复, 恢复后活动结束
/// </summary>
/// <remarks>
/// 书签名就是当前节点标识(Check / Approve), 外部据此知道流程停在哪个节点, 恢复时也按书签名定位书签。
/// </remarks>
public sealed class ApprovalTaskActivity : Activity
{
    /// <summary>
    /// 节点标识(同时作为书签名)
    /// </summary>
    public Input<string> TaskName { get; set; } = default!;

    /// <inheritdoc />
    protected override ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        context.CreateBookmark(new CreateBookmarkArgs
        {
            BookmarkName = context.Get(TaskName)!,
            AutoBurn = true,
            IncludeActivityInstanceId = false,
            Callback = ResumeAsync,
        });

        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// 书签恢复回调: 审批结果已由业务侧落库, 这里只把活动推进到完成, 让流程走向下一节点
    /// </summary>
    /// <param name="context">活动执行上下文</param>
    private static async ValueTask ResumeAsync(ActivityExecutionContext context)
    {
        await context.CompleteActivityAsync();
    }
}
