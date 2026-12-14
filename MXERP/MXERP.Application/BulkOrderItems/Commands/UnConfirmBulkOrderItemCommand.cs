using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 取消确认批量订单项命令(对应 Java UnConfirmBulkOrderItemCommand)
/// </summary>
public sealed class UnConfirmBulkOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public UnConfirmBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public UnConfirmBulkOrderItemCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 取消确认批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class UnConfirmBulkOrderItemCommandHandler : ICommandHandler<UnConfirmBulkOrderItemCommand>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    public UnConfirmBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, IBulkOrderItemRepository bulkOrderItemRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderItemRepository = bulkOrderItemRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task HandleAsync(UnConfirmBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        BulkOrderItem model = await _bulkOrderItemDomainService.UnConfirmAsync(command.Id, cancellationToken);
        await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
