using Cronos;
using MXERP.Domain.Jobs;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Commands;

/// <summary>
/// 添加定时任务命令(对应 Java AddJobCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyJobCommand extends AddJobCommand。
/// </remarks>
public class AddJobCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="name">名称</param>
    /// <param name="beanName">Bean 名称</param>
    /// <param name="methodName">方法名</param>
    /// <param name="cron">Cron 表达式(可空, 空则用默认值)</param>
    /// <param name="remark">备注(可空)</param>
    public AddJobCommand(string name, string beanName, string methodName, string? cron, string? remark)
    {
        Name = name;
        BeanName = beanName;
        MethodName = methodName;
        Cron = cron;
        Remark = remark;
    }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Bean 名称
    /// </summary>
    public string BeanName { get; private set; }

    /// <summary>
    /// 方法名
    /// </summary>
    public string MethodName { get; private set; }

    /// <summary>
    /// Cron 表达式(可空, 空则用默认值)
    /// </summary>
    public string? Cron { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加定时任务处理器(对应 Java AddJobCommandHandler)
/// </summary>
[TransientService]
public sealed class AddJobCommandHandler : ICommandHandler<AddJobCommand, long>
{
    private readonly IJobFactory _factory;
    private readonly IJobRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">任务工厂</param>
    /// <param name="repository">任务仓储</param>
    public AddJobCommandHandler(IJobFactory factory, IJobRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddJobCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 与 Java 一致: cron 为空时跳过校验, 由实体落到默认值
        if (!command.Cron.IsNullOrWhiteSpace()
            && !CronExpression.TryParse(command.Cron, CronFormat.Standard, out _)
            && !CronExpression.TryParse(command.Cron, CronFormat.IncludeSeconds, out _))
        {
            throw new UserFriendlyException("Cron表达式有误!");
        }

        Job model = await _factory.CreateAsync(
            command.Name,
            command.BeanName,
            command.MethodName,
            command.Cron,
            command.Remark,
            cancellationToken
        );

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
        return model.Id;
    }
}
