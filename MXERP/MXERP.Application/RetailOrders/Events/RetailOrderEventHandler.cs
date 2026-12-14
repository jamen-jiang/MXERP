using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Application.RetailOrders.Events;

/// <summary>
/// 散镜订单领域事件处理器: 对齐 Java 侧 RetailOrderEventHandler
/// </summary>
[TransientService]
public sealed class RetailOrderEventHandler : IEventHandler<LeaveStockOrderFinishedEvent>
{
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItemRepository;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchItemRepository">出库批次项仓储</param>
    /// <param name="retailOrderRepository">散镜订单仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public RetailOrderEventHandler(
        ILeaveStockOrderRepository leaveStockOrderRepository,
        ILeaveStockBatchRepository leaveStockBatchRepository,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItemRepository,
        IRetailOrderRepository retailOrderRepository,
        IDistributedLockManager distributedLockManager)
    {
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchItemRepository = leaveStockBatchItemRepository;
        _retailOrderRepository = retailOrderRepository;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 出库单审核通过后: 按出库批次项回写散镜订单项的出库数量
    /// </summary>
    /// <param name="event">出库单审核通过事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.LeaveStockOrder.Id;
        List<LeaveStockOrder> orders = await _leaveStockOrderRepository.GetListByIdsAsync([leaveStockOrderId], cancellationToken);
        LeaveStockOrder? leaveStockOrder = orders.FirstOrDefault();
        if (leaveStockOrder is null)
        {
            throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");
        }

        Dictionary<long, RetailOrder> dict = [];
        foreach (LeaveStockOrderItem leaveStockOrderItem in leaveStockOrder.LeaveStockOrderItems)
        {
            foreach (LeaveStockOrderRelation relation in leaveStockOrderItem.LeaveStockOrderRelations)
            {
                if (relation.RelationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch))
                {
                    continue;
                }

                LeaveStockBatch? leaveStockBatch = await _leaveStockBatchRepository.FindAsync(relation.RelationId, cancellationToken);
                if (leaveStockBatch is null)
                {
                    throw new UserFriendlyException($"出库批次{relation.RelationId}不存在!");
                }

                if (leaveStockBatch.RelationType != nameof(BusinessOrderTypeEnum.RetailOrder))
                {
                    continue;
                }

                IQueryable<LeaveStockBatchItem> batchItemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
                LeaveStockBatchItem? batchItem = batchItemQueryable.FirstOrDefault(x => x.Id == relation.RelationItemId);
                if (batchItem is null)
                {
                    throw new UserFriendlyException($"出库批次项{relation.RelationItemId}不存在!");
                }

                long retailOrderId = leaveStockBatch.RelationId;
                long retailOrderItemId = batchItem.RelationItemId;
                await _distributedLockManager.ExecuteAsync(
                    $"{EntityConst.RetailOrder}:{retailOrderId}",
                    async () =>
                    {
                        if (!dict.TryGetValue(retailOrderId, out RetailOrder? model))
                        {
                            model = await _retailOrderRepository.GetWithDetailsAsync(retailOrderId, cancellationToken);
                            if (model is null)
                            {
                                throw new UserFriendlyException($"散镜订单{retailOrderId}不存在!");
                            }

                            dict[retailOrderId] = model;
                        }

                        RetailOrderItem? retailOrderItem = model.RetailOrderItems.FirstOrDefault(x => x.Id == retailOrderItemId);
                        if (retailOrderItem is null)
                        {
                            throw new UserFriendlyException($"散镜订单项{retailOrderItemId}不存在!");
                        }

                        model.UpdateLeaveStockQty(retailOrderItemId, relation.Qty);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (RetailOrder model in dict.Values)
        {
            await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
