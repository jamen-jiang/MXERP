using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.PurchaseRequisitionOrders.Events;

/// <summary>
/// 申购单领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseRequisitionOrderEventHandler 的 6 个 @DomainEventHandler:
/// <list type="number">
/// <item>工作流日志新增 -> 变更申购单状态;</item>
/// <item>出库计划项新增/删除 -> 维护申购单项的已扣减数量;</item>
/// <item>采购计划项新增/删除 -> 维护申购单项的已定制数量;</item>
/// <item>出库单完成 -> 把出库数量回写到申购单项。</item>
/// </list>
/// </remarks>
[TransientService]
public sealed class PurchaseRequisitionOrderEventHandler :
    IEventHandler<WorkLogAddedEvent>,
    IEventHandler<LeaveStockPlanItemAddedEvent>,
    IEventHandler<LeaveStockPlanItemDeletedEvent>,
    IEventHandler<PurchasePlanItemAddedEvent>,
    IEventHandler<PurchasePlanItemDeletedEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>
{
    private readonly IPurchaseRequisitionOrderRepository _purchaseRequisitionOrderRepository;
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrderRepository">申购单仓储</param>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public PurchaseRequisitionOrderEventHandler(
        IPurchaseRequisitionOrderRepository purchaseRequisitionOrderRepository,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        ILeaveStockBatchRepository leaveStockBatchRepository,
        IDistributedLockManager distributedLockManager)
    {
        _purchaseRequisitionOrderRepository = purchaseRequisitionOrderRepository;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 工作流日志新增后变更申购单状态
    /// </summary>
    /// <param name="event">工作流日志新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(WorkLogAddedEvent @event, CancellationToken cancellationToken = default)
    {
        PurchaseRequisitionOrder? model = await _purchaseRequisitionOrderRepository.GetByIdAsync(@event.BusinessId, cancellationToken);

        // 工作流日志可能来自其它单据, 找不到申购单时直接忽略
        if (model is null)
        {
            return;
        }

        model.ChangeStatus(@event.TaskName, @event.Status);

        await _purchaseRequisitionOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 出库计划项新增后累加申购单项已扣减数量
    /// </summary>
    /// <param name="event">出库计划项新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockPlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        if (!IsPurchaseRequisitionOrder(@event.RelationType))
        {
            return;
        }

        PurchaseRequisitionOrder model = await LoadOrderAsync(@event.RelationId, cancellationToken);

        model.UpdateItemDeductQty(@event.ItemRelationItemId, @event.Qty);

        await _purchaseRequisitionOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 出库计划项删除后扣减申购单项已扣减数量
    /// </summary>
    /// <param name="event">出库计划项删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockPlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        if (!IsPurchaseRequisitionOrder(@event.RelationType))
        {
            return;
        }

        PurchaseRequisitionOrder model = await LoadOrderAsync(@event.RelationId, cancellationToken);

        model.UpdateItemDeductQty(@event.ItemRelationItemId, -@event.Qty);

        await _purchaseRequisitionOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 采购计划项新增后累加申购单项已定制数量
    /// </summary>
    /// <param name="event">采购计划项新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(PurchasePlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        if (!IsPurchaseRequisitionOrder(@event.RelationType))
        {
            return;
        }

        PurchaseRequisitionOrder model = await LoadOrderAsync(@event.RelationId, cancellationToken);

        model.UpdateItemCustomizedQty(@event.ItemRelationItemId, @event.Qty);

        await _purchaseRequisitionOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 采购计划项删除后扣减申购单项已定制数量
    /// </summary>
    /// <param name="event">采购计划项删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(PurchasePlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        if (!IsPurchaseRequisitionOrder(@event.RelationType))
        {
            return;
        }

        PurchaseRequisitionOrder model = await LoadOrderAsync(@event.RelationId, cancellationToken);

        model.UpdateItemCustomizedQty(@event.ItemRelationItemId, -@event.Qty);

        await _purchaseRequisitionOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 出库单完成后回写申购单项的已出库数量
    /// </summary>
    /// <param name="event">出库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.LeaveStockOrder.Id;

        LeaveStockOrder leaveStockOrder = await _leaveStockOrderRepository.GetByIdAsync(leaveStockOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");

        // 同一申购单可能被多个出库批次关联, 这里按申购单Id缓存聚合, 最后统一保存
        Dictionary<long, PurchaseRequisitionOrder> purchaseRequisitionOrders = [];

        foreach (LeaveStockOrderItem leaveStockOrderItem in leaveStockOrder.LeaveStockOrderItems)
        {
            foreach (LeaveStockOrderRelation relation in leaveStockOrderItem.LeaveStockOrderRelations)
            {
                if (relation.RelationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch))
                {
                    continue;
                }

                long leaveStockBatchId = relation.RelationId;

                LeaveStockBatch leaveStockBatch = await _leaveStockBatchRepository.GetWithItemsAsync(leaveStockBatchId, cancellationToken)
                    ?? throw new UserFriendlyException($"出库批次{leaveStockBatchId}不存在!");

                if (!IsPurchaseRequisitionOrder(leaveStockBatch.RelationType))
                {
                    continue;
                }

                LeaveStockBatchItem leaveStockBatchItem = leaveStockBatch.LeaveStockBatchItems.FirstOrDefault(x => x.Id == relation.RelationItemId)
                    ?? throw new UserFriendlyException($"出库批次项{relation.RelationItemId}不存在!");

                long purchaseRequisitionOrderId = leaveStockBatch.RelationId;

                await _distributedLockManager.ExecuteAsync(
                    $"{EntityConst.PurchaseRequisitionOrder}:{purchaseRequisitionOrderId}",
                    async () =>
                    {
                        if (!purchaseRequisitionOrders.TryGetValue(purchaseRequisitionOrderId, out PurchaseRequisitionOrder? purchaseRequisitionOrder))
                        {
                            purchaseRequisitionOrder = await _purchaseRequisitionOrderRepository.GetByIdAsync(purchaseRequisitionOrderId, cancellationToken)
                                ?? throw new UserFriendlyException($"申购单{purchaseRequisitionOrderId}不存在!");

                            purchaseRequisitionOrders[purchaseRequisitionOrderId] = purchaseRequisitionOrder;
                        }

                        purchaseRequisitionOrder.AddItemLeaveStockQty(leaveStockBatchItem.RelationItemId, relation.Qty);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (PurchaseRequisitionOrder purchaseRequisitionOrder in purchaseRequisitionOrders.Values)
        {
            await _purchaseRequisitionOrderRepository.UpdateAsync(purchaseRequisitionOrder, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 关联类型是否申购单
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <returns>是申购单返回 true</returns>
    private static bool IsPurchaseRequisitionOrder(string relationType)
    {
        return relationType == nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder);
    }

    /// <summary>
    /// 查询申购单聚合
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单</returns>
    private async Task<PurchaseRequisitionOrder> LoadOrderAsync(long id, CancellationToken cancellationToken)
    {
        return await _purchaseRequisitionOrderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new UserFriendlyException($"申购单{id}不存在!");
    }
}
