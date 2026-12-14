using Cronos;
using MXERP.Application.Abstractions.Locking;
using MXERP.Application.Jobs.Services;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Hangfire;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 修改定时任务命令(对应 Java ModifyJobCommand extends AddJobCommand): 只多一个 Id
/// </summary>
public sealed class ModifyJobCommand : AddJobCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    /// <param name="name">名称</param>
    /// <param name="beanName">Bean 名称</param>
    /// <param name="methodName">方法名</param>
    /// <param name="cron">Cron 表达式(可空, 空则用默认值)</param>
    /// <param name="remark">备注(可空)</param>
    public ModifyJobCommand(long id, string name, string beanName, string methodName, string? cron, string? remark)
        : base(name, beanName, methodName, cron, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改定时任务处理器(对应 Java ModifyJobCommandHandler)
/// </summary>
[TransientService]
public sealed class ModifyJobCommandHandler : ICommandHandler<ModifyJobCommand, long>
{
    private readonly IJobDomainService _domainService;
    private readonly IJobRepository _repository;
    private readonly IBackgroundJobScheduler _scheduler;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">任务领域服务</param>
    /// <param name="repository">任务仓储</param>
    /// <param name="scheduler">后台任务调度器</param>
    public ModifyJobCommandHandler(IJobDomainService domainService, IJobRepository repository, IBackgroundJobScheduler scheduler)
    {
        _domainService = domainService;
        _repository = repository;
        _scheduler = scheduler;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Job, "command.Id")]
    public async Task<long> HandleAsync(ModifyJobCommand command, CancellationToken cancellationToken)
    {
        if (!command.Cron.IsNullOrWhiteSpace()
            && !CronExpression.TryParse(command.Cron, CronFormat.Standard, out _)
            && !CronExpression.TryParse(command.Cron, CronFormat.IncludeSeconds, out _))
        {
            throw new UserFriendlyException("Cron表达式有误!");
        }

        Job model = await _domainService.ModifyAsync(
            command.Id,
            command.Name,
            command.BeanName,
            command.MethodName,
            command.Cron,
            command.Remark,
            cancellationToken
        );

        // 已启用任务沿用 JobId，同步更新 cron 和执行目标。
        if (model.JobId is not null)
        {
            string jobId = model.JobId;
            model.Start(jobId);
            _scheduler.ScheduleRecurring<JobExecutor>(jobId, model.Cron, x => x.ExecuteAsync(model.BeanName, model.MethodName), TimeZoneInfo.Local);
        }

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
        return model.Id;
    }
}
