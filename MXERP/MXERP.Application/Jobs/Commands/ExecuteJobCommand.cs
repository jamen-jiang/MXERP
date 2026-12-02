using MXERP.Application.Common.Jobs;
using MXERP.Domain.Jobs;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 立即执行定时任务命令(对应 Java ExecuteJobCommand)
/// </summary>
public sealed class ExecuteJobCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    public ExecuteJobCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 立即执行定时任务处理器(对应 Java ExecuteJobCommandHandler)
/// </summary>
/// <remarks>
/// 只触发一次, 不改任务状态、不动周期调度。
/// </remarks>
public sealed class ExecuteJobCommandHandler : ICommandHandler<ExecuteJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJob _backgroundJob;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="backgroundJob">后台任务调度</param>
    public ExecuteJobCommandHandler(IJobRepository repository, IBackgroundJob backgroundJob)
    {
        _repository = repository;
        _backgroundJob = backgroundJob;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ExecuteJobCommand command, CancellationToken cancellationToken)
    {
        Job? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("任务不存在!");
        }

        _backgroundJob.TriggerOnce(model.BeanName, model.MethodName);
    }
}
