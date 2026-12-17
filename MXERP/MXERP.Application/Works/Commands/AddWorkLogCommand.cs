using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Works.Commands;

/// <summary>
/// 添加工作日志命令
/// </summary>
public sealed class AddWorkLogCommand : ICommand
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public AddWorkLogCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    public AddWorkLogCommand(string workflowId, string taskName, long handlerId, string handlerName, string status, string? remark)
    {
        WorkflowId = workflowId;
        TaskName = taskName;
        HandlerId = handlerId;
        Handler = handlerName;
        Status = status;
        Remark = remark;
    }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; private set; } = string.Empty;

    /// <summary>
    /// 任务名称
    /// </summary>
    public string TaskName { get; private set; } = string.Empty;

    /// <summary>
    /// 处理人Id
    /// </summary>
    public long HandlerId { get; private set; }

    /// <summary>
    /// 处理人名称
    /// </summary>
    public string Handler { get; private set; } = string.Empty;

    /// <summary>
    /// 审批状态
    /// </summary>
    public string Status { get; private set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加工作日志命令处理器
/// </summary>
[TransientService]
public sealed class AddWorkLogCommandHandler : ICommandHandler<AddWorkLogCommand>
{
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    public AddWorkLogCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(AddWorkLogCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Work model = await _workRepository.GetByWorkflowIdAsync(command.WorkflowId, cancellationToken)
            ?? throw new UserFriendlyException("工作不存在!");

        model.AddLog(command.TaskName, command.HandlerId, command.Handler, command.Status, command.Remark);
        await _workRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
