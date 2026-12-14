using MXERP.Domain.Routings;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 添加工艺路线命令
/// </summary>
public class AddRoutingCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AddRoutingCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">路线代码</param>
    /// <param name="name">路线名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="steps">工序行列表(可空)</param>
    public AddRoutingCommand(string code, string name, string? remark, List<RoutingStepPayload>? steps)
    {
        Code = code;
        Name = name;
        Remark = remark;
        Steps = steps;
    }

    /// <summary>
    /// 路线代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 路线名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 工序行列表(可空)
    /// </summary>
    public List<RoutingStepPayload>? Steps { get; set; }
}

/// <summary>
/// 添加工艺路线命令处理器
/// </summary>
[TransientService]
public sealed class AddRoutingCommandHandler : ICommandHandler<AddRoutingCommand, long>
{
    private readonly IRoutingDomainService _domainService;
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">路线领域服务</param>
    /// <param name="repository">路线仓储</param>
    public AddRoutingCommandHandler(IRoutingDomainService domainService, IRoutingRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddRoutingCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Routing model = await _domainService.CreateAsync(
            command.Code,
            command.Name,
            command.Remark,
            ToStepData(command.Steps),
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }

    /// <summary>
    /// 入参转换(对齐 Java AddRoutingCommandHandler.toStepData)
    /// </summary>
    /// <param name="steps">工序行入参(可空)</param>
    /// <returns>领域层工序行数据</returns>
    internal static List<RoutingStepData> ToStepData(IReadOnlyCollection<RoutingStepPayload>? steps)
    {
        if (steps is null || steps.Count == 0)
        {
            return [];
        }

        return [.. steps.Select(x => new RoutingStepData(x.WorkStepId, x.Sequence, x.IsMust, x.TimeInMins, x.Remark))];
    }
}
