using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Works.Commands;

/// <summary>
/// 终止工作命令
/// </summary>
public sealed class TerminateWorkCommand : ICommand
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public TerminateWorkCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workId">工作Id</param>
    public TerminateWorkCommand(long workId)
    {
        WorkId = workId;
    }

    /// <summary>
    /// 工作Id
    /// </summary>
    public long WorkId { get; private set; }
}

/// <summary>
/// 终止工作命令处理器
/// </summary>
[TransientService]
public sealed class TerminateWorkCommandHandler : ICommandHandler<TerminateWorkCommand>
{
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    public TerminateWorkCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(TerminateWorkCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Work? model = await _workRepository.FindAsync(command.WorkId, cancellationToken);
        if (model == null)
        {
            return;
        }

        model.Delete();
        await _workRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
