using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 确认批量订单命令(对应 Java ConfirmBulkOrderCommand)
/// </summary>
public sealed class ConfirmBulkOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ConfirmBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public ConfirmBulkOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 确认批量订单命令处理器
/// </summary>
[TransientService]
public sealed class ConfirmBulkOrderCommandHandler : ICommandHandler<ConfirmBulkOrderCommand>
{
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    public ConfirmBulkOrderCommandHandler(IBulkOrderItemRepository bulkOrderItemRepository)
    {
        _bulkOrderItemRepository = bulkOrderItemRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(ConfirmBulkOrderCommand command, CancellationToken cancellationToken = default)
    {
        List<BulkOrderItem> items = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(command.Id, cancellationToken);

        foreach (BulkOrderItem item in items)
        {
            item.Confirm();
            await _bulkOrderItemRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }
    }
}
