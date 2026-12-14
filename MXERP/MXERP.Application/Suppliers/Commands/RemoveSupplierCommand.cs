using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Suppliers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Commands;

/// <summary>
/// 删除供应商命令(对应 Java 的 RemoveSupplierCommand)
/// </summary>
public sealed class RemoveSupplierCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">供应商Id</param>
    public RemoveSupplierCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除供应商处理器
/// </summary>
[TransientService]
public sealed class RemoveSupplierCommandHandler : ICommandHandler<RemoveSupplierCommand>
{
    private readonly ISupplierRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">供应商仓储</param>
    public RemoveSupplierCommandHandler(ISupplierRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Supplier, "command.Id")]
    public async Task HandleAsync(RemoveSupplierCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"供应商{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
