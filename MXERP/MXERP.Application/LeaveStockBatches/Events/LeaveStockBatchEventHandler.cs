using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveWarehouseOrders;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Users;

namespace MXERP.Application.LeaveStockBatches.Events;

/// <summary>
/// 出库批次领域事件处理器: 对齐 Java 侧 LeaveStockBatchEventHandler
/// </summary>
[TransientService]
public sealed class LeaveStockBatchEventHandler :
    IEventHandler<RetailOrderCheckedEvent>,
    IEventHandler<BulkOrderItemConfirmedEvent>,
    IEventHandler<PurchaseRequisitionOrderPurchaseCheckedEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>,
    IEventHandler<LeaveWarehouseOrderItemAddedEvent>,
    IEventHandler<LeaveWarehouseOrderItemDeletedEvent>
{
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly LeaveStockBatchFactory _leaveStockBatchFactory;
    private readonly LeaveStockBatchDomainService _leaveStockBatchDomainService;
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    private readonly ISkuRepository _skuRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchFactory">出库批次工厂</param>
    /// <param name="leaveStockBatchDomainService">出库批次领域服务</param>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="skuRepository">Sku仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="currentUser">当前用户</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public LeaveStockBatchEventHandler(
        ILeaveStockBatchRepository leaveStockBatchRepository,
        LeaveStockBatchFactory leaveStockBatchFactory,
        LeaveStockBatchDomainService leaveStockBatchDomainService,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        ISkuRepository skuRepository,
        ISpuRepository spuRepository,
        ICurrentUser currentUser,
        IDistributedLockManager distributedLockManager)
    {
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchFactory = leaveStockBatchFactory;
        _leaveStockBatchDomainService = leaveStockBatchDomainService;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _currentUser = currentUser;
        _distributedLockManager = distributedLockManager;
    }

    /// <summary>
    /// 散镜订单审核通过后: 逐项生成出库批次
    /// </summary>
    /// <param name="event">散镜订单审核通过事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(RetailOrderCheckedEvent @event, CancellationToken cancellationToken = default)
    {
        RetailOrder retailOrder = @event.RetailOrder;
        foreach (RetailOrderItem retailOrderItem in retailOrder.RetailOrderItems)
        {
            var otherAttributes = new SortedDictionary<string, object?>()
            {
                ["Size"] = retailOrderItem.Diameter,
            };
            if (retailOrderItem.Qty <= 0)
            {
                continue;
            }

            SpecAttributeVO specAttributes = SpecAttributeVO.CreateEndProduct(retailOrderItem.Sph, retailOrderItem.Cyl);
            Spu? spu = await _spuRepository.FindAsync(retailOrderItem.SpuId, cancellationToken);
            if (spu is null)
            {
                throw new UserFriendlyException($"产品{retailOrderItem.SpuId}不存在!");
            }

            string signature = Sku.CalculateSignature(spu.Code, specAttributes);
            Sku? sku = await _skuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
            if (sku is null)
            {
                throw new UserFriendlyException($"产品Sku:{specAttributes.ToSignature()}不存在!");
            }

            LeaveStockBatch model = await _leaveStockBatchFactory.CreateAsync(
                nameof(ProductTypeEnum.EndProduct),
                null,
                null,
                null,
                retailOrder.StoreId,
                retailOrder.CustomerGroupId,
                nameof(BusinessOrderTypeEnum.RetailOrder),
                @event.AggregateRoot.Id,
                null,
                retailOrder.Number,
                retailOrder.CustomerOrderNumber,
                retailOrder.CustomerPONumber,
                null,
                retailOrder.Remark,
                cancellationToken);
            model.AddItem(
                null,
                retailOrderItem.Id,
                retailOrderItem.SalesSpuId,
                retailOrderItem.SalesSpuCode,
                retailOrderItem.CustomerSpuId,
                retailOrderItem.CustomerSpuCode,
                retailOrderItem.SpuId,
                sku.Id,
                retailOrderItem.WarehouseId,
                retailOrderItem.Qty,
                sku.SpecAttributes,
                otherAttributes);
            await _leaveStockBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 批量订单项确认后: 生成出库批次
    /// </summary>
    /// <param name="event">批量订单项确认事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(BulkOrderItemConfirmedEvent @event, CancellationToken cancellationToken = default)
    {
        List<LeaveStockBatch> list = await _leaveStockBatchDomainService.GenerateFromBulkOrderItemAsync(@event.AggregateRoot.Id, cancellationToken);
        foreach (LeaveStockBatch model in list)
        {
            await _leaveStockBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 申购单审核通过后: 生成出库批次
    /// </summary>
    /// <param name="event">申购单审核通过事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(PurchaseRequisitionOrderPurchaseCheckedEvent @event, CancellationToken cancellationToken = default)
    {
        LeaveStockBatch? model = await _leaveStockBatchDomainService.GenerateFromCheckPurchaseRequisitionOrderAsync(@event.AggregateRoot.Id, cancellationToken);
        if (model is null)
        {
            return;
        }

        await _leaveStockBatchRepository.InsertAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 出库单完成后: 累加出库批次出库数量
    /// </summary>
    /// <param name="event">出库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.AggregateRoot.Id;
        LeaveStockOrder leaveStockOrder = await _leaveStockOrderRepository.FindAsync(leaveStockOrderId, cancellationToken) ?? throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");
        Dictionary<long, LeaveStockBatch> dict = [];
        foreach (LeaveStockOrderItem leaveStockOrderItem in leaveStockOrder.LeaveStockOrderItems)
        {
            List<LeaveStockOrderRelation> relations = leaveStockOrderItem.LeaveStockOrderRelations
                .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch))
                .ToList();
            foreach (LeaveStockOrderRelation relation in relations)
            {
                long leaveStockBatchId = relation.RelationId;

                await _distributedLockManager.ExecuteAsync(
                    EntityConst.LeaveStockBatch + ":" + leaveStockBatchId,
                    async () =>
                    {
                        if (!dict.TryGetValue(leaveStockBatchId, out LeaveStockBatch? leaveStockBatch))
                        {
                            leaveStockBatch = await _leaveStockBatchRepository.FindAsync(leaveStockBatchId, cancellationToken) ?? throw new UserFriendlyException($"出库批次{leaveStockBatchId}不存在!");
                            dict[leaveStockBatchId] = leaveStockBatch;
                        }

                        await _leaveStockBatchDomainService.UpdateLeaveStockQtyAsync(leaveStockBatch, relation.RelationItemId, relation.Qty, _currentUser.GetId(), _currentUser.Name ?? string.Empty, cancellationToken);
                    },
                    cancellationToken: cancellationToken);
            }
        }

        foreach (LeaveStockBatch leaveStockBatch in dict.Values)
        {
            await _leaveStockBatchRepository.UpdateAsync(leaveStockBatch, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 出仓单项新增后: 累加出库批次开票数量
    /// </summary>
    /// <param name="event">出仓单项新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(LeaveWarehouseOrderItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        await _distributedLockManager.ExecuteAsync(
            EntityConst.LeaveStockBatch + ":" + @event.LeaveStockBatchId,
            async () =>
            {
                LeaveStockBatch model = await _leaveStockBatchRepository.FindAsync(@event.LeaveStockBatchId, cancellationToken) ?? throw new UserFriendlyException($"出库批次{@event.LeaveStockBatchId}不存在!");
                model.UpdateBillingQty(@event.SalesSpuId, @event.SpuId, @event.WarehouseId, @event.Qty);
                await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
            },
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 出仓单项删除后: 扣减出库批次开票数量
    /// </summary>
    /// <param name="event">出仓单项删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task HandleAsync(LeaveWarehouseOrderItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        await _distributedLockManager.ExecuteAsync(
            EntityConst.LeaveStockBatch + ":" + @event.LeaveStockBatchId,
            async () =>
            {
                LeaveStockBatch model = await _leaveStockBatchRepository.FindAsync(@event.LeaveStockBatchId, cancellationToken) ?? throw new UserFriendlyException($"出库批次{@event.LeaveStockBatchId}不存在!");
                model.UpdateBillingQty(@event.SalesSpuId, @event.SpuId, @event.WarehouseId, -@event.Qty);
                await _leaveStockBatchRepository.UpdateAsync(model, autoSave: true, cancellationToken);
            },
            cancellationToken: cancellationToken);
    }
}
