using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Positions;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Positions.Commands;

/// <summary>
/// 删除仓位命令(对应 Java 的 RemovePositionCommand)
/// </summary>
public sealed class RemovePositionCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓位Id</param>
    public RemovePositionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 仓位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除仓位处理器
/// </summary>
[TransientService]
public sealed class RemovePositionCommandHandler : ICommandHandler<RemovePositionCommand>
{
    private readonly IPositionRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓位仓储</param>
    public RemovePositionCommandHandler(IPositionRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Position, "command.Id")]
    public async Task HandleAsync(RemovePositionCommand command, CancellationToken cancellationToken)
    {
        Position position = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"仓位{command.Id}不存在!");

        // 先走领域对象的 Delete(): 仓储的 DeleteAsync 只是把实体标记为 Deleted, 不会触发聚合自身的校验
        position.Delete();

        await _repository.UpdateAsync(position, autoSave: true, cancellationToken: cancellationToken);
    }
}
