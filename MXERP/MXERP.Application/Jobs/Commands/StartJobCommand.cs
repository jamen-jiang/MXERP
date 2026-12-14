using MXERP.Application.Jobs.Services;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
using Snow.DependencyInjection;
using Snow.Hangfire;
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
[TransientService]
public sealed class StartJobCommandHandler : ICommandHandler<StartJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJobScheduler _scheduler;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="scheduler">后台任务调度器</param>
    public StartJobCommandHandler(IJobRepository repository, IBackgroundJobScheduler scheduler)
    {
        _repository = repository;
        _scheduler = scheduler;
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

        string jobId = model.JobId ?? Guid.NewGuid().ToString("N");
        model.Start(jobId);
        _scheduler.ScheduleRecurring<JobExecutor>(jobId, model.Cron, x => x.ExecuteAsync(model.BeanName, model.MethodName), TimeZoneInfo.Local);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
