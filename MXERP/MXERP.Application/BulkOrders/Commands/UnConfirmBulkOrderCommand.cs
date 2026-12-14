using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 取消确认批量订单命令(对应 Java UnConfirmBulkOrderCommand)
/// </summary>
public sealed class UnConfirmBulkOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public UnConfirmBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public UnConfirmBulkOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 取消确认批量订单命令处理器
/// </summary>
[TransientService]
public sealed class UnConfirmBulkOrderCommandHandler : ICommandHandler<UnConfirmBulkOrderCommand>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    public UnConfirmBulkOrderCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderItemRepository bulkOrderItemRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderItemRepository = bulkOrderItemRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(UnConfirmBulkOrderCommand command, CancellationToken cancellationToken = default)
    {
        List<BulkOrderItem> items = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(command.Id, cancellationToken);

        foreach (BulkOrderItem item in items)
        {
            BulkOrderItem model = await _bulkOrderItemDomainService.UnConfirmAsync(item.Id, cancellationToken);
            await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
