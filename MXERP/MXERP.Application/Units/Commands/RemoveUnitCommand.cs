using MXERP.Domain.Units;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Units.Commands;

/// <summary>
/// 删除单位命令(对应 Java 的 RemoveUnitCommand)
/// </summary>
public sealed class RemoveUnitCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">单位Id</param>
    public RemoveUnitCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除单位处理器
/// </summary>
[TransientService]
public sealed class RemoveUnitCommandHandler : ICommandHandler<RemoveUnitCommand>
{
    private readonly IUnitRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">单位仓储</param>
    public RemoveUnitCommandHandler(IUnitRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Unit, "command.Id")]
    public async Task HandleAsync(RemoveUnitCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"单位{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
