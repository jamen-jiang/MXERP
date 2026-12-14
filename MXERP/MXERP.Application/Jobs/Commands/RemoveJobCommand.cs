using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
using Snow.DependencyInjection;
using Snow.Hangfire;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 删除定时任务命令(对应 Java RemoveJobCommand)
/// </summary>
public sealed class RemoveJobCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    public RemoveJobCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除定时任务处理器(对应 Java RemoveJobCommandHandler)
/// </summary>
/// <remarks>实体 <c>Delete()</c> 只置软删标记, 所以保存必须走 Update 而不是物理删除。</remarks>
[TransientService]
public sealed class RemoveJobCommandHandler : ICommandHandler<RemoveJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJobScheduler _scheduler;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="scheduler">后台任务调度器</param>
    public RemoveJobCommandHandler(IJobRepository repository, IBackgroundJobScheduler scheduler)
    {
        _repository = repository;
        _scheduler = scheduler;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Job, "command.Id")]
    public async Task HandleAsync(RemoveJobCommand command, CancellationToken cancellationToken)
    {
        Job? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("任务不存在!");
        }

        if (model.JobId is not null)
        {
            _scheduler.DeleteRecurring(model.JobId);
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
