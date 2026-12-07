using Elsa.Workflows;
using MXERP.Application.Works.Commands;
using Snow.Messaging;

namespace MXERP.Application.Workflows;

/// <summary>
/// 结束工作(对应 Java WorkflowCompletedListener 的 FinishWorkCommand)
/// </summary>
public sealed class FinishWorkActivity : Activity
{
    /// <inheritdoc />
    protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        ICommandBus commandBus = context.GetRequiredService<ICommandBus>();
        await commandBus.SendAsync(
            new FinishWorkCommand(context.WorkflowExecutionContext.Id),
            context.CancellationToken);
        await context.CompleteActivityAsync();
    }
}
