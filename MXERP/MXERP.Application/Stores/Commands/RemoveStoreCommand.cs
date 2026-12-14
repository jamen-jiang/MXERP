using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Stores.Commands;

/// <summary>
/// 删除门店命令(对应 Java 的 RemoveStoreCommand)
/// </summary>
public sealed class RemoveStoreCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">门店Id</param>
    public RemoveStoreCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除门店处理器
/// </summary>
[TransientService]
public sealed class RemoveStoreCommandHandler : ICommandHandler<RemoveStoreCommand>
{
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">门店仓储</param>
    public RemoveStoreCommandHandler(IStoreRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Store, "command.Id")]
    public async Task HandleAsync(RemoveStoreCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"门店{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
