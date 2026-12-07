using MXERP.Application.Common.Jobs;
using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 停用定时任务命令(对应 Java StopJobCommand)
/// </summary>
public sealed class StopJobCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    public StopJobCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 停用定时任务处理器(对应 Java StopJobCommandHandler)
/// </summary>
public sealed class StopJobCommandHandler : ICommandHandler<StopJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJob _backgroundJob;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="backgroundJob">后台任务调度</param>
    public StopJobCommandHandler(IJobRepository repository, IBackgroundJob backgroundJob)
    {
        _repository = repository;
        _backgroundJob = backgroundJob;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Job, "command.Id")]
    public async Task HandleAsync(StopJobCommand command, CancellationToken cancellationToken)
    {
        Job? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("任务不存在!");
        }

        model.Stop();
        _backgroundJob.DeleteRecurring(command.Id.ToString());
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
