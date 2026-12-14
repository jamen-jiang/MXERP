using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.PurchaseOrders;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.PurchaseBatches.Events;

/// <summary>
/// 采购批次领域事件处理器
/// </summary>
/// <remarks>
/// 对齐 Java 侧 PurchaseBatchEventHandler: 批量订单项确认 / 申购单采购审核 / 采购单新增 / 采购单取消 / 出库批次完成
/// 五类事件驱动采购批次的生成与已采购数量回写。
/// </remarks>
[TransientService]
public sealed class PurchaseBatchEventHandler :
    IEventHandler<BulkOrderItemConfirmedEvent>,
    IEventHandler<PurchaseRequisitionOrderPurchaseCheckedEvent>,
    IEventHandler<PurchaseOrderAddedEvent>,
    IEventHandler<PurchaseOrderCanceledEvent>,
    IEventHandler<LeaveStockBatchFinishedEvent>
{
    private readonly IPurchaseBatchDomainService _purchaseBatchDomainService;
    private readonly IPurchaseBatchRepository _purchaseBatchRepository;
    private readonly IReadOnlyRepository<PurchaseOrder> _purchaseOrderRepository;
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchDomainService">采购批次领域服务</param>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="purchaseOrderRepository">采购单仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public PurchaseBatchEventHandler(
        IPurchaseBatchDomainService purchaseBatchDomainService,
        IPurchaseBatchRepository purchaseBatchRepository,
        IReadOnlyRepository<PurchaseOrder> purchaseOrderRepository,
        IDistributedLockManager distributedLockManager)
    {
        _purchaseBatchDomainService = purchaseBatchDomainService;
        _purchaseBatchRepository = purchaseBatchRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 批量订单项确认: 生成采购批次
    /// </summary>
    /// <param name="event">批量订单项确认事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(BulkOrderItemConfirmedEvent @event, CancellationToken cancellationToken = default)
    {
        List<PurchaseBatch> models = await _purchaseBatchDomainService.GenerateFromBulkOrderItemAsync(@event.AggregateRoot.Id, cancellationToken);

        foreach (PurchaseBatch model in models)
        {
            await _purchaseBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 申购单采购审核: 生成采购批次
    /// </summary>
    /// <param name="event">申购单采购审核事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(PurchaseRequisitionOrderPurchaseCheckedEvent @event, CancellationToken cancellationToken = default)
    {
        PurchaseBatch? model = await _purchaseBatchDomainService.GenerateFromCheckPurchaseRequisitionOrderAsync(@event.AggregateRoot.Id, cancellationToken);

        if (model is null)
        {
            return;
        }

        await _purchaseBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 采购单新增: 已采购数量加
    /// </summary>
    /// <param name="event">采购单新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task HandleAsync(PurchaseOrderAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return UpdatePurchaseBatchQtyAsync(@event.AggregateRoot.Id, 1d, cancellationToken);
    }

    /// <summary>
    /// 采购单取消: 已采购数量减
    /// </summary>
    /// <param name="event">采购单取消事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task HandleAsync(PurchaseOrderCanceledEvent @event, CancellationToken cancellationToken = default)
    {
        return UpdatePurchaseBatchQtyAsync(@event.AggregateRoot.Id, -1d, cancellationToken);
    }

    /// <summary>
    /// 出库批次完成: 生成采购批次
    /// </summary>
    /// <param name="event">出库批次完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockBatchFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        List<PurchaseBatch> models = await _purchaseBatchDomainService.GenerateFromLeaveStockBatchAsync(@event.LeaveStockBatch.Id, cancellationToken);

        foreach (PurchaseBatch model in models)
        {
            await _purchaseBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 按采购单的采购批次关联回写已采购数量
    /// </summary>
    /// <param name="purchaseOrderId">采购单Id</param>
    /// <param name="sign">符号: 1 为新增, -1 为取消</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task UpdatePurchaseBatchQtyAsync(long purchaseOrderId, double sign, CancellationToken cancellationToken)
    {
        PurchaseOrder? purchaseOrder = await _purchaseOrderRepository.FindAsync(purchaseOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"采购单{purchaseOrderId}不存在!");

        Dictionary<long, PurchaseBatch> cache = [];

        foreach (PurchaseOrderItem item in purchaseOrder.PurchaseOrderItems)
        {
            List<PurchaseOrderRelation> relations = item.PurchaseOrderRelations
                .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.PurchaseBatch))
                .ToList();

            foreach (PurchaseOrderRelation relation in relations)
            {
                long purchaseBatchId = relation.RelationId;

                await _distributedLockManager.ExecuteAsync(
                    $"{EntityConst.PurchaseBatch}:{purchaseBatchId}",
                    async () =>
                    {
                        if (!cache.TryGetValue(purchaseBatchId, out PurchaseBatch? purchaseBatch))
                        {
                            purchaseBatch = await _purchaseBatchRepository.FindAsync(purchaseBatchId, cancellationToken)
                                ?? throw new UserFriendlyException($"采购批次{purchaseBatchId}不存在!");

                            cache[purchaseBatchId] = purchaseBatch;
                        }

                        purchaseBatch.UpdatePurchaseQty(relation.RelationItemId, sign * relation.Qty);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (PurchaseBatch purchaseBatch in cache.Values)
        {
            await _purchaseBatchRepository.UpdateAsync(purchaseBatch, autoSave: true, cancellationToken);
        }
    }
}

