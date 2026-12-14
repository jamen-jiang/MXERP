using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Routings;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 删除工艺路线命令
/// </summary>
public sealed class RemoveRoutingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public RemoveRoutingCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">路线Id</param>
    public RemoveRoutingCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除工艺路线命令处理器
/// </summary>
[TransientService]
public sealed class RemoveRoutingCommandHandler : ICommandHandler<RemoveRoutingCommand>
{
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">路线仓储</param>
    public RemoveRoutingCommandHandler(IRoutingRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Routing, "command.Id")]
    public async Task HandleAsync(RemoveRoutingCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Routing? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"路线{command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
