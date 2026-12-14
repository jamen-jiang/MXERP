using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSpuOtherAssignItems;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Commands;

/// <summary>
/// 删除销售产品其他分配项命令
/// </summary>
public sealed class RemoveSalesSpuOtherAssignItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">分配项Id</param>
    public RemoveSalesSpuOtherAssignItemCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 分配项Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除销售产品其他分配项命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSalesSpuOtherAssignItemCommandHandler : ICommandHandler<RemoveSalesSpuOtherAssignItemCommand>
{
    private readonly ISalesSpuOtherAssignItemRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">销售产品其他分配项仓储</param>
    public RemoveSalesSpuOtherAssignItemCommandHandler(ISalesSpuOtherAssignItemRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSpuOtherAssignItem, "command.Id")]
    public async Task HandleAsync(RemoveSalesSpuOtherAssignItemCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpuOtherAssignItem? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException($"销售产品其他分配项{command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
