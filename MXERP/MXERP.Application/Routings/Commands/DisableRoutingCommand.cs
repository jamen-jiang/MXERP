using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Routings;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 停用工艺路线命令
/// </summary>
public sealed class DisableRoutingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public DisableRoutingCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">路线Id</param>
    public DisableRoutingCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 停用工艺路线命令处理器
/// </summary>
[TransientService]
public sealed class DisableRoutingCommandHandler : ICommandHandler<DisableRoutingCommand>
{
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">路线仓储</param>
    public DisableRoutingCommandHandler(IRoutingRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Routing, "command.Id")]
    public async Task HandleAsync(DisableRoutingCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Routing? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"路线{command.Id}不存在!");
        }

        model.Disable();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
