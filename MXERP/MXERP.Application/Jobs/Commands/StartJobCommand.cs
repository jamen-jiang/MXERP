using MXERP.Application.Common.Jobs;
using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 启用定时任务命令(对应 Java StartJobCommand)
/// </summary>
public sealed class StartJobCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    public StartJobCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 启用定时任务处理器(对应 Java StartJobCommandHandler)
/// </summary>
public sealed class StartJobCommandHandler : ICommandHandler<StartJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJob _backgroundJob;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="backgroundJob">后台任务调度</param>
    public StartJobCommandHandler(IJobRepository repository, IBackgroundJob backgroundJob)
    {
        _repository = repository;
        _backgroundJob = backgroundJob;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Job, "command.Id")]
    public async Task HandleAsync(StartJobCommand command, CancellationToken cancellationToken)
    {
        Job? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("任务不存在!");
        }

        model.Start();
        _backgroundJob.ScheduleRecurring(model.Id.ToString(), model.Cron, model.BeanName, model.MethodName);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
