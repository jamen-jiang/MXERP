using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Routings;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 修改工艺路线命令
/// </summary>
public sealed class ModifyRoutingCommand : AddRoutingCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyRoutingCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">路线Id</param>
    /// <param name="code">路线代码</param>
    /// <param name="name">路线名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="steps">工序行列表(可空)</param>
    public ModifyRoutingCommand(long id, string code, string name, string? remark, List<RoutingStepPayload>? steps)
        : base(code, name, remark, steps)
    {
        Id = id;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改工艺路线命令处理器
/// </summary>
[TransientService]
public sealed class ModifyRoutingCommandHandler : ICommandHandler<ModifyRoutingCommand, long>
{
    private readonly IRoutingDomainService _domainService;
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">路线领域服务</param>
    /// <param name="repository">路线仓储</param>
    public ModifyRoutingCommandHandler(IRoutingDomainService domainService, IRoutingRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Routing, "command.Id")]
    public async Task<long> HandleAsync(ModifyRoutingCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Routing model = await _domainService.ModifyAsync(
            command.Id,
            command.Name,
            command.Remark,
            AddRoutingCommandHandler.ToStepData(command.Steps),
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
