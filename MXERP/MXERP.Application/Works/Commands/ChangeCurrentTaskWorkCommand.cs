using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Works.Commands;

/// <summary>
/// 修改当前任务命令
/// </summary>
public sealed class ChangeCurrentTaskWorkCommand : ICommand
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public ChangeCurrentTaskWorkCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    public ChangeCurrentTaskWorkCommand(string workflowId, string currentTask, string currentTaskAssigner)
    {
        WorkflowId = workflowId;
        CurrentTask = currentTask;
        CurrentTaskAssigner = currentTaskAssigner;
    }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; private set; } = string.Empty;

    /// <summary>
    /// 当前任务
    /// </summary>
    public string CurrentTask { get; private set; } = string.Empty;

    /// <summary>
    /// 当前任务分配人
    /// </summary>
    public string CurrentTaskAssigner { get; private set; } = string.Empty;
}

/// <summary>
/// 修改当前任务命令处理器
/// </summary>
[TransientService]
public sealed class ChangeCurrentTaskWorkCommandHandler : ICommandHandler<ChangeCurrentTaskWorkCommand>
{
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    public ChangeCurrentTaskWorkCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(ChangeCurrentTaskWorkCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Work model = await _workRepository.GetByWorkflowIdAsync(command.WorkflowId, cancellationToken)
            ?? throw new UserFriendlyException("工作不存在!");

        model.Modify(command.CurrentTask, command.CurrentTaskAssigner);
        await _workRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
