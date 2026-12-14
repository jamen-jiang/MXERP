using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Commands;

/// <summary>
/// 删除仓库命令(对应 Java RemoveWarehouseCommand)
/// </summary>
public sealed class RemoveWarehouseCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓库Id</param>
    public RemoveWarehouseCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除仓库命令处理器
/// </summary>
[TransientService]
public sealed class RemoveWarehouseCommandHandler : ICommandHandler<RemoveWarehouseCommand>
{
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓库仓储</param>
    public RemoveWarehouseCommandHandler(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Warehouse, "command.Id")]
    public async Task HandleAsync(RemoveWarehouseCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"仓库{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken);
    }
}
