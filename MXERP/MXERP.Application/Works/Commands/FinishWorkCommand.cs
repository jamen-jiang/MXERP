using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Works.Commands;

/// <summary>
/// 完成工作命令
/// </summary>
public sealed class FinishWorkCommand : ICommand
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public FinishWorkCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workflowId">工作流Id</param>
    public FinishWorkCommand(string workflowId)
    {
        WorkflowId = workflowId;
    }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; private set; } = string.Empty;
}

/// <summary>
/// 完成工作命令处理器
/// </summary>
[TransientService]
public sealed class FinishWorkCommandHandler : ICommandHandler<FinishWorkCommand>
{
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    public FinishWorkCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(FinishWorkCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Work model = await _workRepository.GetByWorkflowIdAsync(command.WorkflowId, cancellationToken)
            ?? throw new UserFriendlyException("工作不存在!");

        model.Finish();
        await _workRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
