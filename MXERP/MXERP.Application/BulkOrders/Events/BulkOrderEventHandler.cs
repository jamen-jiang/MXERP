using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.BulkOrders.Events;

/// <summary>
/// 批量订单事件处理器: 维护批量订单的扣减数量 / 定制数量 / 出库数量
/// <para>项级维护见 <see cref="BulkOrderItems.Events.BulkOrderItemEventHandler"/>, 此处维护订单聚合上的汇总值。</para>
/// </summary>
public sealed class BulkOrderEventHandler :
    IEventHandler<LeaveStockPlanItemAddedEvent>,
    IEventHandler<LeaveStockPlanItemDeletedEvent>,
    IEventHandler<PurchasePlanItemAddedEvent>,
    IEventHandler<PurchasePlanItemDeletedEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>
{
    /// <summary>
    /// 批量订单仓储
    /// </summary>
    private readonly IBulkOrderRepository _bulkOrderRepository;

    /// <summary>
    /// 出库单仓储
    /// </summary>
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;

    /// <summary>
    /// 出库批次仓储
    /// </summary>
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;

    /// <summary>
    /// 分布式锁
    /// </summary>
    private readonly DistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器注入
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public BulkOrderEventHandler(
        IBulkOrderRepository bulkOrderRepository,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        ILeaveStockBatchRepository leaveStockBatchRepository,
        DistributedLockManager distributedLockManager)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 出库计划项添加后: 累加批量订单扣减数量
    /// </summary>
    /// <param name="event">出库计划项添加事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.BulkOrder, "event.RelationId")]
    public Task HandleAsync(LeaveStockPlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeDeductQtyAsync(@event.RelationType, @event.RelationId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库计划项删除后: 扣减批量订单扣减数量
    /// </summary>
    /// <param name="event">出库计划项删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.BulkOrder, "event.RelationId")]
    public Task HandleAsync(LeaveStockPlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeDeductQtyAsync(@event.RelationType, @event.RelationId, -@event.Qty, cancellationToken);
    }

    /// <summary>
    /// 采购计划项添加后: 累加批量订单定制数量
    /// </summary>
    /// <param name="event">采购计划项添加事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.BulkOrder, "event.RelationId")]
    public Task HandleAsync(PurchasePlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeCustomizedQtyAsync(@event.RelationType, @event.RelationId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 采购计划项删除后: 扣减批量订单定制数量
    /// </summary>
    /// <param name="event">采购计划项删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.BulkOrder, "event.RelationId")]
    public Task HandleAsync(PurchasePlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        return ChangeCustomizedQtyAsync(@event.RelationType, @event.RelationId, -@event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库单完成后: 累加批量订单出库数量
    /// </summary>
    /// <param name="event">出库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.LeaveStockOrder.Id;
        LeaveStockOrder? leaveStockOrder = await _leaveStockOrderRepository.GetByIdAsync(leaveStockOrderId, cancellationToken);
        if (leaveStockOrder is null)
        {
            throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");
        }

        Dictionary<long, BulkOrder> dict = [];
        foreach (LeaveStockOrderItem leaveStockOrderItem in leaveStockOrder.LeaveStockOrderItems)
        {
            foreach (LeaveStockOrderRelation relation in leaveStockOrderItem.LeaveStockOrderRelations
                .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch)))
            {
                LeaveStockBatch? leaveStockBatch = await _leaveStockBatchRepository.FindAsync(relation.RelationId, includeDetails: false, cancellationToken);
                if (leaveStockBatch is null)
                {
                    throw new UserFriendlyException($"出库批次{relation.RelationId}不存在!");
                }

                if (leaveStockBatch.RelationType != nameof(BusinessOrderTypeEnum.BulkOrder))
                {
                    continue;
                }

                long bulkOrderId = leaveStockBatch.RelationId;

                await _distributedLockManager.ExecuteAsync(
                    $"{EntityConst.BulkOrder}:{bulkOrderId}",
                    async () =>
                    {
                        if (!dict.TryGetValue(bulkOrderId, out BulkOrder? model))
                        {
                            model = await _bulkOrderRepository.FindAsync(bulkOrderId, includeDetails: false, cancellationToken);
                            if (model is null)
                            {
                                throw new UserFriendlyException($"批量订单{bulkOrderId}不存在!");
                            }

                            dict[bulkOrderId] = model;
                        }

                        model.UpdateLeaveStockQty(relation.Qty);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (BulkOrder model in dict.Values)
        {
            await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 调整批量订单扣减数量
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">批量订单Id</param>
    /// <param name="qty">变动数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ChangeDeductQtyAsync(string relationType, long relationId, double qty, CancellationToken cancellationToken)
    {
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder))
        {
            return;
        }

        BulkOrder? model = await _bulkOrderRepository.FindAsync(relationId, includeDetails: false, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"批量订单{relationId}不存在!");
        }

        model.UpdateDeductQty(qty);
        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 调整批量订单定制数量
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">批量订单Id</param>
    /// <param name="qty">变动数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ChangeCustomizedQtyAsync(string relationType, long relationId, double qty, CancellationToken cancellationToken)
    {
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder))
        {
            return;
        }

        BulkOrder? model = await _bulkOrderRepository.FindAsync(relationId, includeDetails: false, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"批量订单{relationId}不存在!");
        }

        model.UpdateCustomizedQty(qty);
        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
