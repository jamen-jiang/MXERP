using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.BulkOrderItems.Events;

/// <summary>
/// 批量订单项事件处理器: 维护批量订单项的扣减数量/定制数量/出库数量
/// </summary>
[TransientService]
public sealed class BulkOrderItemEventHandler :
    IEventHandler<LeaveStockPlanItemAddedEvent>,
    IEventHandler<LeaveStockPlanItemDeletedEvent>,
    IEventHandler<PurchasePlanItemAddedEvent>,
    IEventHandler<PurchasePlanItemDeletedEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>
{
    /// <summary>
    /// 批量订单项仓储
    /// </summary>
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    /// <summary>
    /// 出库单仓储
    /// </summary>
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    /// <summary>
    /// 出库批次仓储
    /// </summary>
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;

    /// <summary>
    /// 构造器注入
    /// </summary>
    public BulkOrderItemEventHandler(
        IBulkOrderItemRepository bulkOrderItemRepository,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        ILeaveStockBatchRepository leaveStockBatchRepository)
    {
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
    }

    /// <summary>
    /// 出库计划项添加后: 累加批量订单项扣减数量
    /// </summary>
    [DistributedLock(EntityConst.BulkOrderItem, "event.RelationItemId")]
    public Task HandleAsync(LeaveStockPlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeDeductQtyAsync(@event.RelationType, @event.RelationItemId, @event.ItemRelationItemId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库计划项删除后: 扣减批量订单项扣减数量
    /// </summary>
    [DistributedLock(EntityConst.BulkOrderItem, "event.RelationItemId")]
    public Task HandleAsync(LeaveStockPlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeDeductQtyAsync(@event.RelationType, @event.RelationItemId, @event.ItemRelationItemId, -@event.Qty, cancellationToken);
    }

    /// <summary>
    /// 采购计划项添加后: 累加批量订单项定制数量
    /// </summary>
    [DistributedLock(EntityConst.BulkOrderItem, "event.RelationItemId")]
    public Task HandleAsync(PurchasePlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeCustomizedQtyAsync(@event.RelationType, @event.RelationItemId, @event.ItemRelationItemId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 采购计划项删除后: 扣减批量订单项定制数量
    /// </summary>
    [DistributedLock(EntityConst.BulkOrderItem, "event.RelationItemId")]
    public Task HandleAsync(PurchasePlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeCustomizedQtyAsync(@event.RelationType, @event.RelationItemId, @event.ItemRelationItemId, -@event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库单完成后: 累加批量订单项出库数量
    /// </summary>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.LeaveStockOrder.Id;
        LeaveStockOrder? leaveStockOrder = await _leaveStockOrderRepository.GetByIdAsync(leaveStockOrderId, cancellationToken);
        if (leaveStockOrder == null)
        {
            throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");
        }

        Dictionary<long, BulkOrderItem> dict = [];
        foreach (LeaveStockOrderItem leaveStockOrderItem in leaveStockOrder.LeaveStockOrderItems)
        {
            foreach (LeaveStockOrderRelation relation in leaveStockOrderItem.LeaveStockOrderRelations
                .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch)))
            {
                LeaveStockBatch? leaveStockBatch = await _leaveStockBatchRepository.GetWithItemsAsync(relation.RelationId, cancellationToken);
                if (leaveStockBatch == null)
                {
                    throw new UserFriendlyException($"出库批次{relation.RelationId}不存在!");
                }

                if (leaveStockBatch.RelationType != nameof(BusinessOrderTypeEnum.BulkOrder))
                {
                    continue;
                }

                LeaveStockBatchItem? leaveStockBatchItem = leaveStockBatch.LeaveStockBatchItems
                    .FirstOrDefault(x => x.Id == relation.RelationItemId);
                if (leaveStockBatchItem == null)
                {
                    throw new UserFriendlyException($"出库批次项{relation.RelationItemId}不存在!");
                }

                long bulkOrderItemId = leaveStockBatch.RelationItemId ?? 0L;
                if (!dict.TryGetValue(bulkOrderItemId, out BulkOrderItem? bulkOrderItem))
                {
                    bulkOrderItem = await _bulkOrderItemRepository.GetWithDetailsAsync(bulkOrderItemId, cancellationToken);
                    if (bulkOrderItem == null)
                    {
                        throw new UserFriendlyException($"批量订单项{bulkOrderItemId}不存在!");
                    }

                    dict[bulkOrderItemId] = bulkOrderItem;
                }

                bulkOrderItem.UpdateLeaveStockQty(leaveStockBatchItem.RelationItemId, relation.Qty);
            }
        }

        foreach (BulkOrderItem item in dict.Values)
        {
            await _bulkOrderItemRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 调整批量订单项扣减数量
    /// </summary>
    private async Task ChangeDeductQtyAsync(string relationType, long? relationItemId, long itemRelationItemId, double qty, CancellationToken cancellationToken)
    {
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder))
        {
            return;
        }

        long bulkOrderItemId = relationItemId ?? 0L;
        BulkOrderItem? model = await _bulkOrderItemRepository.GetWithDetailsAsync(bulkOrderItemId, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException($"批量订单项{bulkOrderItemId}不存在!");
        }

        model.UpdateDeductQty(itemRelationItemId, qty);
        await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 调整批量订单项定制数量
    /// </summary>
    private async Task ChangeCustomizedQtyAsync(string relationType, long? relationItemId, long itemRelationItemId, double qty, CancellationToken cancellationToken)
    {
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder))
        {
            return;
        }

        long bulkOrderItemId = relationItemId ?? 0L;
        BulkOrderItem? model = await _bulkOrderItemRepository.GetWithDetailsAsync(bulkOrderItemId, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException($"批量订单项{bulkOrderItemId}不存在!");
        }

        model.UpdateCustomizedQty(itemRelationItemId, qty);
        await _bulkOrderItemRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
