using MXERP.Application.Common.Jobs;
using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Jobs;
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
public sealed class ModifyJobCommandHandler : ICommandHandler<ModifyJobCommand, long>
{
    private readonly IJobDomainService _domainService;
    private readonly IJobRepository _repository;
    private readonly IBackgroundJob _backgroundJob;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">任务领域服务</param>
    /// <param name="repository">任务仓储</param>
    /// <param name="backgroundJob">后台任务调度</param>
    public ModifyJobCommandHandler(IJobDomainService domainService, IJobRepository repository, IBackgroundJob backgroundJob)
    {
        _domainService = domainService;
        _repository = repository;
        _backgroundJob = backgroundJob;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Job, "command.Id")]
    public async Task<long> HandleAsync(ModifyJobCommand command, CancellationToken cancellationToken)
    {
        CronExpressionHelper.Validate(command.Cron);

        Job model = await _domainService.ModifyAsync(
            command.Id,
            command.Name,
            command.BeanName,
            command.MethodName,
            command.Cron,
            command.Remark,
            cancellationToken
        );

        // 与 Java 一致: 任务已启用时同步更新调度中的 cron
        if (model.IsEnable)
        {
            _backgroundJob.ScheduleRecurring(model.Id.ToString(), model.Cron, model.BeanName, model.MethodName);
        }

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
        return model.Id;
    }
}
