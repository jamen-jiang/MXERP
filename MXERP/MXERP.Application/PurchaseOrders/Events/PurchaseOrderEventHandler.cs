using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.PurchaseOrders.Events;

/// <summary>
/// 采购单领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseOrderEventHandler 的 @DomainEventHandler:
/// 入库单完成后, 把入库数量回写到关联的采购单项。
/// </remarks>
[TransientService]
public sealed class PurchaseOrderEventHandler : IEventHandler<EnterStockOrderFinishedEvent>
{
    private readonly IEnterStockOrderRepository _enterStockOrderRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="enterStockOrderRepository">入库单仓储</param>
    /// <param name="purchaseOrderRepository">采购单仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public PurchaseOrderEventHandler(
        IEnterStockOrderRepository enterStockOrderRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        IDistributedLockManager distributedLockManager)
    {
        _enterStockOrderRepository = enterStockOrderRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 入库单完成后回写采购单项的已入库数量
    /// </summary>
    /// <param name="event">入库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(EnterStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long enterStockOrderId = @event.EnterStockOrder.Id;

        EnterStockOrder enterStockOrder = await _enterStockOrderRepository.GetByIdAsync(enterStockOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"入库单{enterStockOrderId}不存在!");

        // 同一采购单可能被多个入库单项关联, 这里按采购单Id缓存聚合, 最后统一保存
        Dictionary<long, PurchaseOrder> purchaseOrders = [];

        foreach (EnterStockOrderItem enterStockOrderItem in enterStockOrder.EnterStockOrderItems)
        {
            foreach (EnterStockOrderRelation relation in enterStockOrderItem.EnterStockOrderRelations)
            {
                if (relation.RelationType != nameof(BusinessOrderTypeEnum.PurchaseOrder))
                {
                    continue;
                }

                long purchaseOrderId = relation.RelationId;

                await _distributedLockManager.ExecuteAsync(
                    $"{EntityConst.PurchaseOrder}:{purchaseOrderId}",
                    async () =>
                    {
                        if (!purchaseOrders.TryGetValue(purchaseOrderId, out PurchaseOrder? purchaseOrder))
                        {
                            purchaseOrder = await _purchaseOrderRepository.GetByIdAsync(purchaseOrderId, cancellationToken)
                                ?? throw new UserFriendlyException($"采购单{purchaseOrderId}不存在!");

                            purchaseOrders[purchaseOrderId] = purchaseOrder;
                        }

                        purchaseOrder.AddEnterStockQty(relation.RelationItemId, relation.Qty);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (PurchaseOrder purchaseOrder in purchaseOrders.Values)
        {
            await _purchaseOrderRepository.UpdateAsync(purchaseOrder, autoSave: true, cancellationToken);
        }
    }
}
