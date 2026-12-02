using MXERP.Application.Common.Jobs;
using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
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
public sealed class RemoveJobCommandHandler : ICommandHandler<RemoveJobCommand>
{
    private readonly IJobRepository _repository;
    private readonly IBackgroundJob _backgroundJob;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    /// <param name="backgroundJob">后台任务调度</param>
    public RemoveJobCommandHandler(IJobRepository repository, IBackgroundJob backgroundJob)
    {
        _repository = repository;
        _backgroundJob = backgroundJob;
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

        model.Delete();
        _backgroundJob.DeleteRecurring(command.Id.ToString());
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
