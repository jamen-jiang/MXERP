using MXERP.Application.Stocks.Services;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stocks;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.Stocks.Events;

/// <summary>
/// 库存领域事件处理器: 对齐 Java 侧 StockEventHandler
/// </summary>
public sealed class StockEventHandler :
    IEventHandler<SkuDeletedEvent>,
    IEventHandler<BulkOrderItemUnConfirmedEvent>,
    IEventHandler<BulkOrderCanceledEvent>,
    IEventHandler<LeaveStockPlanItemAddedEvent>,
    IEventHandler<LeaveStockPlanItemDeletedEvent>,
    IEventHandler<LeaveStockBatchThawStockEvent>,
    IEventHandler<LeaveStockBatchCanceledEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>,
    IEventHandler<EnterStockOrderFinishedEvent>
{
    private readonly IStockRepository _stockRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    private readonly IEnterStockOrderRepository _enterStockOrderRepository;
    private readonly IStockService _stockService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="stockRepository">库存仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="bulkOrderItemRepository">批发订单明细仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="enterStockOrderRepository">入库单仓储</param>
    /// <param name="stockService">库存服务</param>
    public StockEventHandler(
        IStockRepository stockRepository,
        ISpuRepository spuRepository,
        ILeaveStockPlanRepository leaveStockPlanRepository,
        IBulkOrderItemRepository bulkOrderItemRepository,
        ILeaveStockBatchRepository leaveStockBatchRepository,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        IEnterStockOrderRepository enterStockOrderRepository,
        IStockService stockService)
    {
        _stockRepository = stockRepository;
        _spuRepository = spuRepository;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _enterStockOrderRepository = enterStockOrderRepository;
        _stockService = stockService;
    }

    /// <summary>
    /// Sku删除后: 该Sku已存在库存则不允许删除
    /// </summary>
    /// <param name="event">Sku删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(SkuDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        long skuId = @event.AggregateRoot.Id;
        List<Stock> stocks = await _stockRepository.GetListBySkuIdAsync(skuId, cancellationToken);
        if (stocks.Count == 0)
        {
            return;
        }

        Spu? spu = await _spuRepository.FindAsync(@event.SpuId, includeDetails: false, cancellationToken);
        if (spu != null)
        {
            throw new UserFriendlyException("产品:" + spu.Code + " Sku:" + SkuAttributeUtils.ToText(@event.KeyAttributes) + "库存已存在,不允许删除!");
        }
    }

    /// <summary>
    /// 批发订单明细弃审后: 再次冻结库存
    /// </summary>
    /// <param name="event">批发订单明细弃审事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(BulkOrderItemUnConfirmedEvent @event, CancellationToken cancellationToken = default)
    {
        long itemId = @event.AggregateRoot.Id;
        LeaveStockPlan? plan = await GetPlanWithItemsAsync(nameof(BusinessOrderTypeEnum.BulkOrder), @event.BulkOrderId, itemId, cancellationToken);
        if (plan == null)
        {
            return;
        }

        foreach (LeaveStockPlanItem planItem in plan.LeaveStockPlanItems)
        {
            await _stockService.FreezeStockAgainAsync(planItem.SkuId, planItem.WarehouseId, planItem.Qty, cancellationToken);
        }
    }

    /// <summary>
    /// 批发订单取消后: 解冻库存
    /// </summary>
    /// <param name="event">批发订单取消事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(BulkOrderCanceledEvent @event, CancellationToken cancellationToken = default)
    {
        long bulkOrderId = @event.AggregateRoot.Id;
        List<BulkOrderItem> items = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(bulkOrderId, cancellationToken);
        foreach (BulkOrderItem item in items)
        {
            LeaveStockPlan? plan = await GetPlanWithItemsAsync(nameof(BusinessOrderTypeEnum.BulkOrder), bulkOrderId, item.Id, cancellationToken);
            if (plan == null)
            {
                continue;
            }

            foreach (LeaveStockPlanItem planItem in plan.LeaveStockPlanItems)
            {
                await _stockService.ThawStockAsync(planItem.SkuId, planItem.WarehouseId, planItem.Qty, cancellationToken);
            }
        }
    }

    /// <summary>
    /// 出库计划明细添加后: 冻结库存
    /// </summary>
    /// <param name="event">出库计划明细添加事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task HandleAsync(LeaveStockPlanItemAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return _stockService.FreezeStockAsync(@event.SkuId, @event.WarehouseId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库计划明细删除后: 解冻库存
    /// </summary>
    /// <param name="event">出库计划明细删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task HandleAsync(LeaveStockPlanItemDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        return _stockService.ThawStockAsync(@event.SkuId, @event.WarehouseId, @event.Qty, cancellationToken);
    }

    /// <summary>
    /// 出库批次解冻: 逐项解冻库存
    /// </summary>
    /// <param name="event">出库批次解冻事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockBatchThawStockEvent @event, CancellationToken cancellationToken = default)
    {
        LeaveStockBatch leaveStockBatch = @event.LeaveStockBatch;
        if (leaveStockBatch.LeaveStockPlanId == null)
        {
            return;
        }

        LeaveStockBatch? batch = await GetBatchWithItemsAsync(leaveStockBatch.Id, cancellationToken);
        if (batch == null)
        {
            return;
        }

        foreach (LeaveStockBatchItem item in batch.LeaveStockBatchItems)
        {
            await _stockService.ThawStockAsync(item.SkuId, item.WarehouseId, item.Qty, cancellationToken);
        }
    }

    /// <summary>
    /// 出库批次取消后: 逐项解冻库存
    /// </summary>
    /// <param name="event">出库批次取消事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockBatchCanceledEvent @event, CancellationToken cancellationToken = default)
    {
        LeaveStockBatch leaveStockBatch = @event.LeaveStockBatch;
        bool isSupportedRelation = leaveStockBatch.RelationType == nameof(BusinessOrderTypeEnum.BulkOrder)
            || leaveStockBatch.RelationType == nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder);
        if (!isSupportedRelation || leaveStockBatch.IsThaw || leaveStockBatch.LeaveStockPlanId == null)
        {
            return;
        }

        LeaveStockBatch? batch = await GetBatchWithItemsAsync(leaveStockBatch.Id, cancellationToken);
        if (batch == null)
        {
            return;
        }

        foreach (LeaveStockBatchItem item in batch.LeaveStockBatchItems)
        {
            await _stockService.ThawStockAsync(item.SkuId, item.WarehouseId, item.Qty, cancellationToken);
        }
    }

    /// <summary>
    /// 出库单完成后: 逐项减少库存
    /// </summary>
    /// <param name="event">出库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long orderId = @event.AggregateRoot.Id;
        LeaveStockOrder? order = await _leaveStockOrderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new UserFriendlyException("出库单" + orderId + "不存在!");
        }

        foreach (LeaveStockOrderItem item in order.LeaveStockOrderItems)
        {
            await _stockService.SubtractQtyAsync(item.SkuId, item.WarehouseId, item.Qty, cancellationToken);
        }
    }

    /// <summary>
    /// 入库单完成后: 逐项增加库存
    /// </summary>
    /// <param name="event">入库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(EnterStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long orderId = @event.AggregateRoot.Id;
        EnterStockOrder? order = await _enterStockOrderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new UserFriendlyException("入库单" + orderId + "不存在!");
        }

        foreach (EnterStockOrderItem item in order.EnterStockOrderItems)
        {
            await _stockService.AddQtyAsync(item.SkuId, item.WarehouseId, item.Qty, cancellationToken);
        }
    }

    /// <summary>
    /// 按业务关系取出库计划(含明细)
    /// </summary>
    private async Task<LeaveStockPlan?> GetPlanWithItemsAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken)
    {
        return await _leaveStockPlanRepository.GetWithItemsByRelationAsync(relationType, relationId, relationItemId, cancellationToken);
    }

    /// <summary>
    /// 取出库批次(含明细)
    /// </summary>
    private async Task<LeaveStockBatch?> GetBatchWithItemsAsync(long id, CancellationToken cancellationToken)
    {
        return await _leaveStockBatchRepository.GetWithItemsAsync(id, cancellationToken);
    }
}
