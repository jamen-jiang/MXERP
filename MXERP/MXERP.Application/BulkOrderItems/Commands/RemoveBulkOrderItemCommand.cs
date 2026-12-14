using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 删除批量订单项命令(对应 Java RemoveBulkOrderItemCommand)
/// </summary>
public sealed class RemoveBulkOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public RemoveBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public RemoveBulkOrderItemCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class RemoveBulkOrderItemCommandHandler : ICommandHandler<RemoveBulkOrderItemCommand>
{
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    public RemoveBulkOrderItemCommandHandler(IBulkOrderItemRepository bulkOrderItemRepository)
    {
        _bulkOrderItemRepository = bulkOrderItemRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task HandleAsync(RemoveBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        BulkOrderItem model = await _bulkOrderItemRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"批量订单项{command.Id}不存在!");

        model.Delete();
        await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
