using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stocks;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.BulkOrderItems;

/// <summary>
/// 批量订单项领域服务, 负责批量订单项的增删改和销售SKU行同步
/// </summary>
[ScopedService]
public class BulkOrderItemDomainService
{
    /// <summary>
    /// 批量订单仓储
    /// </summary>
    private readonly IBulkOrderRepository _bulkOrderRepository;
    /// <summary>
    /// 批量订单项仓储
    /// </summary>
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    /// <summary>
    /// 出库计划仓储
    /// </summary>
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    /// <summary>
    /// 采购计划仓储
    /// </summary>
    private readonly IPurchasePlanRepository _purchasePlanRepository;
    /// <summary>
    /// 出库计划工厂
    /// </summary>
    private readonly LeaveStockPlanFactory _leaveStockPlanFactory;
    /// <summary>
    /// 采购计划工厂
    /// </summary>
    private readonly PurchasePlanFactory _purchasePlanFactory;
    /// <summary>
    /// 出库计划领域服务
    /// </summary>
    private readonly LeaveStockPlanDomainService _leaveStockPlanDomainService;
    /// <summary>
    /// 采购计划领域服务
    /// </summary>
    private readonly PurchasePlanDomainService _purchasePlanDomainService;
    /// <summary>
    /// 出库批次仓储
    /// </summary>
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    /// <summary>
    /// 采购批次仓储
    /// </summary>
    private readonly IPurchaseBatchRepository _purchaseBatchRepository;
    /// <summary>
    /// 销售产品仓储
    /// </summary>
    private readonly ISalesSpuRepository _salesSpuRepository;
    /// <summary>
    /// SKU仓储
    /// </summary>
    private readonly ISkuRepository _skuRepository;
    /// <summary>
    /// 产品仓储
    /// </summary>
    private readonly ISpuRepository _spuRepository;
    /// <summary>
    /// 库存仓储
    /// </summary>
    private readonly IStockRepository _stockRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    /// <param name="leaveStockPlanFactory">出库计划工厂</param>
    /// <param name="purchasePlanFactory">采购计划工厂</param>
    /// <param name="leaveStockPlanDomainService">出库计划领域服务</param>
    /// <param name="purchasePlanDomainService">采购计划领域服务</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="skuRepository">SKU仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="stockRepository">库存仓储</param>
    public BulkOrderItemDomainService(IBulkOrderRepository bulkOrderRepository, IBulkOrderItemRepository bulkOrderItemRepository, ILeaveStockPlanRepository leaveStockPlanRepository, IPurchasePlanRepository purchasePlanRepository, LeaveStockPlanFactory leaveStockPlanFactory, PurchasePlanFactory purchasePlanFactory, LeaveStockPlanDomainService leaveStockPlanDomainService, PurchasePlanDomainService purchasePlanDomainService, ILeaveStockBatchRepository leaveStockBatchRepository, IPurchaseBatchRepository purchaseBatchRepository, ISalesSpuRepository salesSpuRepository, ISkuRepository skuRepository, ISpuRepository spuRepository, IStockRepository stockRepository)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
        _leaveStockPlanFactory = leaveStockPlanFactory;
        _purchasePlanFactory = purchasePlanFactory;
        _leaveStockPlanDomainService = leaveStockPlanDomainService;
        _purchasePlanDomainService = purchasePlanDomainService;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _purchaseBatchRepository = purchaseBatchRepository;
        _salesSpuRepository = salesSpuRepository;
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _stockRepository = stockRepository;
    }

    /// <summary>
    /// 创建批量订单项
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="salesSpuCode">销售产品Code</param>
    /// <param name="customerSpuId">客人产品Id(可空)</param>
    /// <param name="customerSpuCode">客人产品Code(可空)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="packetInfo">包装信息(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    /// <param name="attachments">附件集合(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项</returns>
    public async Task<BulkOrderItem> CreateAsync(long bulkOrderId, long salesSpuId, string salesSpuCode, long? customerSpuId, string? customerSpuCode, long spuId, long warehouseId, string? packetInfo, string? remark, IReadOnlyCollection<long>? attachmentIds, IReadOnlyDictionary<string, byte[]>? attachments, CancellationToken cancellationToken = default)
    {
        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单:{bulkOrderId}不存在!");
        }

        if (bulkOrder.Status != nameof(BulkOrderStatusEnum.Pending))
        {
            throw new UserFriendlyException($"批量订单{bulkOrder.Number}当前状态不允许添加批量订单项!");
        }

        bool isExist = await _bulkOrderItemRepository.IsExistByBulkOrderIdAndSalesSpuIdExcludeIdAsync(bulkOrderId, salesSpuId, null, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException($"销售产品{salesSpuId} 已存在!");
        }

        return new BulkOrderItem(bulkOrderId, salesSpuId, salesSpuCode, customerSpuId, customerSpuCode, spuId, warehouseId, packetInfo, remark, attachmentIds, attachments);
    }

    /// <summary>
    /// 修改批量订单项(按Id查询后修改)
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="customerSpuId">客人产品Id(可空)</param>
    /// <param name="customerSpuCode">客人产品Code(可空)</param>
    /// <param name="packetInfo">包装信息(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    /// <param name="attachments">附件集合(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项</returns>
    public async Task<BulkOrderItem> ModifyAsync(long id, long? customerSpuId, string? customerSpuCode, string? packetInfo, string? remark, IReadOnlyCollection<long>? attachmentIds, IReadOnlyDictionary<string, byte[]>? attachments, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? item = await _bulkOrderItemRepository.GetWithDetailsAsync(id, cancellationToken);
        if (item is null)
        {
            throw new UserFriendlyException($"批量订单项{id}不存在!");
        }

        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(item.BulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单:{item.BulkOrderId}不存在!");
        }

        if (bulkOrder.Status != nameof(BulkOrderStatusEnum.Pending))
        {
            throw new UserFriendlyException($"批量订单{bulkOrder.Number}当前状态不允许修改批量订单项!");
        }

        item.Modify(item.SalesSpuCode, customerSpuId, customerSpuCode, item.SpuId, item.WarehouseId, packetInfo, remark, attachmentIds, attachments);
        return item;
    }

    /// <summary>
    /// 取消确认
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项</returns>
    public async Task<BulkOrderItem> UnConfirmAsync(long id, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? model = await _bulkOrderItemRepository.GetWithDetailsAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"批量订单项{id}不存在!");
        }

        bool hasLeaveStockBatch = await _leaveStockBatchRepository.IsExistByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), model.BulkOrderId, model.Id, cancellationToken);
        if (hasLeaveStockBatch)
        {
            throw new UserFriendlyException($"批量订单项{id}已生成出库批次不允许取消确认!");
        }

        bool hasPurchaseBatch = await _purchaseBatchRepository.IsExistByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), model.BulkOrderId, model.Id, cancellationToken);
        if (hasPurchaseBatch)
        {
            throw new UserFriendlyException($"批量订单项{id}已生成采购批次不允许取消确认!");
        }

        model.UnConfirm();
        return model;
    }

    /// <summary>
    /// 同步销售SKU行列表
    /// </summary>
    /// <param name="item">批量订单项</param>
    /// <param name="salesSkus">目标销售SKU行列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task SyncSalesSkusAsync(BulkOrderItem item, IReadOnlyCollection<BulkOrderItemSalesSkuData>? salesSkus, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<BulkOrderItemSalesSkuData> target = salesSkus ?? new List<BulkOrderItemSalesSkuData>();

        SalesSpu? salesSpu = await _salesSpuRepository.GetWithDetailsAsync(item.SalesSpuId, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException($"销售产品:{item.SalesSpuCode}不存在!");
        }

        long[] spuIds = salesSpu.SalesSpuAssignItems.Where(x => !x.IsDeleted).Select(x => x.SpuId).Distinct().ToArray();
        List<Spu> spus = spuIds.Length == 0
            ? new List<Spu>()
            : await _spuRepository.GetByIdsAsync(spuIds, cancellationToken);
        List<Sku> skus = spuIds.Length == 0
            ? new List<Sku>()
            : await _skuRepository.GetListBySpuIdsAsync(spuIds, cancellationToken);
        var signaturesBySpuId = spus.ToDictionary(
            spu => spu.Id,
            spu => skus.Where(sku => sku.SpuId == spu.Id).Select(sku => sku.AttributesSignature).ToHashSet(StringComparer.Ordinal));

        HashSet<string> targetSignatures = new(StringComparer.Ordinal);
        foreach (BulkOrderItemSalesSkuData data in target)
        {
            string signature = data.SpecAttributes?.ToSignature() ?? string.Empty;
            if (!targetSignatures.Add(signature))
            {
                throw new UserFriendlyException($"销售产品:{salesSpu.Code} 存在重复光度:{signature}!");
            }

            bool exists = spus.Any(spu => signaturesBySpuId[spu.Id].Contains(Sku.CalculateSignature(spu.Code, data.SpecAttributes)));
            if (!exists)
            {
                throw new UserFriendlyException($"销售产品:{salesSpu.Code} 的关联产品中不存在光度:{data.SpecAttributes?.ToSignature()}!");
            }
        }

        List<BulkOrderItemSalesSku> toRemoves = item.BulkOrderItemSalesSkus
            .Where(x => !targetSignatures.Contains(x.SpecAttributes?.ToSignature() ?? string.Empty))
            .ToList();
        foreach (BulkOrderItemSalesSku salesSku in toRemoves)
        {
            item.DeleteLine(salesSku.Id);
        }

        var existingMap = new Dictionary<string, BulkOrderItemSalesSku>(StringComparer.Ordinal);
        foreach (BulkOrderItemSalesSku salesSku in item.BulkOrderItemSalesSkus)
        {
            if (salesSku.IsDeleted)
            {
                continue;
            }

            existingMap[salesSku.SpecAttributes?.ToSignature() ?? string.Empty] = salesSku;
        }

        foreach (BulkOrderItemSalesSkuData data in target)
        {
            string signature = data.SpecAttributes?.ToSignature() ?? string.Empty;
            if (existingMap.TryGetValue(signature, out BulkOrderItemSalesSku? existing))
            {
                item.ModifyLine(existing.Id, data.OtherAttributes, data.Qty);
            }
            else
            {
                item.AddLine(data.SpecAttributes, data.OtherAttributes, data.Qty);
            }
        }
    }

    /// <summary>
    /// 分配批量订单项
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="leaveStockPlanSkuInfos">出库计划Sku信息列表</param>
    /// <param name="purchasePlanSkuInfos">采购计划Sku信息列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    public async Task<BulkOrderItemAssignResult> AssignItemAsync(long id, IReadOnlyCollection<SkuInfoData> leaveStockPlanSkuInfos, IReadOnlyCollection<SkuInfoData> purchasePlanSkuInfos, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? bulkOrderItem = await _bulkOrderItemRepository.GetWithDetailsAsync(id, cancellationToken);
        if (bulkOrderItem is null)
        {
            throw new UserFriendlyException($"批量订单项:{id}不存在!");
        }

        if (bulkOrderItem.IsConfirm)
        {
            throw new UserFriendlyException($"批量订单项:{id}已确认不允许分配!");
        }

        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderItem.BulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单:{bulkOrderItem.BulkOrderId}不存在!");
        }

        string businessOrderType = nameof(BusinessOrderTypeEnum.BulkOrder);

        LeaveStockPlan? leaveStockPlan = await _leaveStockPlanRepository.GetByRelationAsync(businessOrderType, bulkOrder.Id, id, cancellationToken);
        if (leaveStockPlan is null)
        {
            leaveStockPlan = await _leaveStockPlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        PurchasePlan? purchasePlan = await _purchasePlanRepository.GetByRelationAsync(businessOrderType, bulkOrder.Id, id, cancellationToken);
        if (purchasePlan is null)
        {
            purchasePlan = await _purchasePlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        var leaveStockPlanItems = new List<LeaveStockPlanItemData>();
        double leaveStockQtySum = leaveStockPlanSkuInfos.Sum(x => x.Qty);
        if (leaveStockQtySum > 0)
        {
            foreach (SkuInfoData skuInfo in leaveStockPlanSkuInfos)
            {
                if (skuInfo.Qty <= 0)
                {
                    continue;
                }

                Sku? sku = await _skuRepository.FindAsync(skuInfo.SkuId, cancellationToken);
                if (sku is null)
                {
                    throw new UserFriendlyException($"产品Sku {skuInfo.SkuId}不存在!");
                }

                BulkOrderItemSalesSku? salesSku = bulkOrderItem.BulkOrderItemSalesSkus
                    .FirstOrDefault(x => AreEqual(sku.SpecAttributes, x.SpecAttributes));
                if (salesSku is null)
                {
                    throw new UserFriendlyException($"批量订单:{bulkOrder.Number}销售产品:{bulkOrderItem.SalesSpuCode}产品Sku:{sku.SpecAttributes?.ToSignature()}不存在!");
                }

                double otherQty = leaveStockPlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);
                if (salesSku.Qty - otherQty < skuInfo.Qty)
                {
                    throw new UserFriendlyException($"批量订单:{bulkOrder.Number}销售产品:{bulkOrderItem.SalesSpuCode}产品Sku:{sku.SpecAttributes?.ToSignature()}超出可生成数量!");
                }

                leaveStockPlanItems.Add(new LeaveStockPlanItemData(salesSku.Id, bulkOrderItem.SalesSpuId, bulkOrderItem.SalesSpuCode, bulkOrderItem.CustomerSpuId, bulkOrderItem.CustomerSpuCode, skuInfo.SkuId, skuInfo.WarehouseId, skuInfo.Qty, salesSku.SpecAttributes, salesSku.OtherAttributes));
            }
        }

        var purchasePlanItems = new List<PurchasePlanItemData>();
        double purchaseQtySum = purchasePlanSkuInfos.Sum(x => x.Qty);
        if (purchaseQtySum > 0)
        {
            foreach (SkuInfoData skuInfo in purchasePlanSkuInfos)
            {
                if (skuInfo.Qty <= 0)
                {
                    continue;
                }

                Sku? sku = await _skuRepository.FindAsync(skuInfo.SkuId, cancellationToken);
                if (sku is null)
                {
                    throw new UserFriendlyException($"产品Sku {skuInfo.SkuId}不存在!");
                }

                BulkOrderItemSalesSku? salesSku = bulkOrderItem.BulkOrderItemSalesSkus
                    .FirstOrDefault(x => AreEqual(sku.SpecAttributes, x.SpecAttributes));
                if (salesSku is null)
                {
                    throw new UserFriendlyException($"批量订单:{bulkOrder.Number}销售产品:{bulkOrderItem.SalesSpuCode}产品Sku:{sku.SpecAttributes?.ToSignature()}不存在!");
                }

                double otherQty = purchasePlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);
                otherQty = otherQty + leaveStockPlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);
                if (salesSku.Qty - otherQty < skuInfo.Qty)
                {
                    throw new UserFriendlyException($"批量订单:{bulkOrder.Number}销售产品:{bulkOrderItem.SalesSpuCode}:产品Sku:{sku.SpecAttributes?.ToSignature()}超出可生成数量!");
                }

                purchasePlanItems.Add(new PurchasePlanItemData(salesSku.Id, bulkOrderItem.SalesSpuId, bulkOrderItem.SalesSpuCode, bulkOrderItem.CustomerSpuId, bulkOrderItem.CustomerSpuCode, skuInfo.SkuId, skuInfo.WarehouseId, skuInfo.Qty, salesSku.SpecAttributes, salesSku.OtherAttributes));
            }
        }

        await _leaveStockPlanDomainService.SyncLeaveStockPlanItemsAsync(leaveStockPlan, leaveStockPlanItems, cancellationToken);
        await _purchasePlanDomainService.SyncPurchasePlanItemsAsync(purchasePlan, purchasePlanItems, cancellationToken);

        return new BulkOrderItemAssignResult(leaveStockPlan, purchasePlan);
    }

    /// <summary>
    /// 自动分配单项(按Id)
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    public async Task<BulkOrderItemAssignResult> AutomaticAssignItemAsync(long id, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? bulkOrderItem = await _bulkOrderItemRepository.GetWithDetailsAsync(id, cancellationToken);
        if (bulkOrderItem is null)
        {
            throw new UserFriendlyException($"批量订单项:{id}不存在!");
        }

        if (bulkOrderItem.IsConfirm)
        {
            throw new UserFriendlyException($"批量订单项:{id}已确认不允许分配!");
        }

        return await AutomaticAssignItemAsync(bulkOrderItem, cancellationToken);
    }

    /// <summary>
    /// 自动分配单项(按聚合)
    /// </summary>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    public async Task<BulkOrderItemAssignResult> AutomaticAssignItemAsync(BulkOrderItem bulkOrderItem, CancellationToken cancellationToken = default)
    {
        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderItem.BulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单:{bulkOrderItem.BulkOrderId}不存在!");
        }

        if (bulkOrderItem.IsConfirm)
        {
            throw new UserFriendlyException($"批量订单项:{bulkOrderItem.Id}已确认不允许分配!");
        }

        return await DoAutomaticAssignAsync(bulkOrder, bulkOrderItem, cancellationToken);
    }

    /// <summary>
    /// 全订购分配单项(按Id)
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    public async Task<BulkOrderItemAssignResult> AllCustomizedAssignItemAsync(long id, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? bulkOrderItem = await _bulkOrderItemRepository.GetWithDetailsAsync(id, cancellationToken);
        if (bulkOrderItem is null)
        {
            throw new UserFriendlyException($"批量订单项:{id}不存在!");
        }

        if (bulkOrderItem.IsConfirm)
        {
            throw new UserFriendlyException($"批量订单项:{id}已确认不允许分配!");
        }

        return await AllCustomizedAssignItemAsync(bulkOrderItem, cancellationToken);
    }

    /// <summary>
    /// 全订购分配单项(按聚合)
    /// </summary>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    public async Task<BulkOrderItemAssignResult> AllCustomizedAssignItemAsync(BulkOrderItem bulkOrderItem, CancellationToken cancellationToken = default)
    {
        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderItem.BulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单:{bulkOrderItem.BulkOrderId}不存在!");
        }

        if (bulkOrderItem.IsConfirm)
        {
            throw new UserFriendlyException($"批量订单项:{bulkOrderItem.Id}已确认不允许分配!");
        }

        return await DoAllCustomizedAssignAsync(bulkOrder, bulkOrderItem, cancellationToken);
    }

    /// <summary>
    /// 自动分配单项
    /// </summary>
    /// <param name="bulkOrder">批量订单</param>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    private async Task<BulkOrderItemAssignResult> DoAutomaticAssignAsync(BulkOrder bulkOrder, BulkOrderItem bulkOrderItem, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = await _salesSpuRepository.GetWithDetailsAsync(bulkOrderItem.SalesSpuId, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException($"批量订单{bulkOrder.Number}:销售产品不存在!");
        }

        string businessOrderType = nameof(BusinessOrderTypeEnum.BulkOrder);

        LeaveStockPlan? leaveStockPlan = await _leaveStockPlanRepository.GetWithItemsByRelationAsync(businessOrderType, bulkOrder.Id, bulkOrderItem.Id, cancellationToken);
        if (leaveStockPlan is null)
        {
            leaveStockPlan = await _leaveStockPlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        PurchasePlan? purchasePlan = await _purchasePlanRepository.GetByRelationAsync(businessOrderType, bulkOrder.Id, bulkOrderItem.Id, cancellationToken);
        if (purchasePlan is null)
        {
            purchasePlan = await _purchasePlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        var leaveStockPlanItems = new List<LeaveStockPlanItemData>();
        var purchasePlanItems = new List<PurchasePlanItemData>();

        List<SalesSpuAssignItem> sortedBySequence = salesSpu.SalesSpuAssignItems
            .OrderBy(x => x.Sequence)
            .ToList();

        Dictionary<long, string> spuCodes = await GetSpuCodesAsync(sortedBySequence.Select(x => x.SpuId), cancellationToken);

        foreach (SalesSpuAssignItem assignItem in sortedBySequence)
        {
            foreach (BulkOrderItemSalesSku salesSku in bulkOrderItem.BulkOrderItemSalesSkus)
            {
                if (!spuCodes.TryGetValue(assignItem.SpuId, out string? spuCode))
                {
                    continue;
                }

                string signature = Sku.CalculateSignature(spuCode, salesSku.SpecAttributes);
                Sku? sku = await _skuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
                if (sku is null)
                {
                    continue;
                }

                Stock? stock = await _stockRepository.GetBySkuIdAndWarehouseIdAsync(sku.Id, assignItem.WarehouseId, cancellationToken);

                double otherQty = leaveStockPlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);

                double alreadyQty = leaveStockPlan.LeaveStockPlanItems
                    .Where(x => x.SkuId == sku.Id && x.WarehouseId == assignItem.WarehouseId)
                    .Sum(x => x.Qty);

                double noAssignQty = salesSku.Qty - otherQty;
                if (stock is null || noAssignQty <= 0)
                {
                    continue;
                }

                double actualQty = stock.GetActualQty() + alreadyQty;
                double remainQty = actualQty - noAssignQty;
                if (remainQty >= 0)
                {
                    leaveStockPlanItems.Add(GetLeaveStockPlanItem(bulkOrderItem, sku, assignItem.WarehouseId, noAssignQty));
                }
                else if (actualQty > 0)
                {
                    leaveStockPlanItems.Add(GetLeaveStockPlanItem(bulkOrderItem, sku, assignItem.WarehouseId, actualQty));
                }
            }
        }

        List<SalesSpuAssignItem> sortedByPriority = salesSpu.SalesSpuAssignItems
            .OrderByDescending(x => x.IsPriorityCustomized)
            .ThenBy(x => x.Sequence)
            .ToList();

        foreach (SalesSpuAssignItem assignItem in sortedByPriority)
        {
            foreach (BulkOrderItemSalesSku salesSku in bulkOrderItem.BulkOrderItemSalesSkus)
            {
                if (!spuCodes.TryGetValue(assignItem.SpuId, out string? spuCode))
                {
                    continue;
                }

                string signature = Sku.CalculateSignature(spuCode, salesSku.SpecAttributes);
                Sku? sku = await _skuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
                if (sku is null)
                {
                    continue;
                }

                double otherQty = leaveStockPlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);
                otherQty = otherQty + purchasePlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);

                double noAssignQty = salesSku.Qty - otherQty;
                if (noAssignQty > 0)
                {
                    purchasePlanItems.Add(GetPurchasePlanItem(bulkOrderItem, sku, assignItem.WarehouseId, noAssignQty));
                }
            }
        }

        await _leaveStockPlanDomainService.SyncLeaveStockPlanItemsAsync(leaveStockPlan, leaveStockPlanItems, cancellationToken);
        await _purchasePlanDomainService.SyncPurchasePlanItemsAsync(purchasePlan, purchasePlanItems, cancellationToken);

        return new BulkOrderItemAssignResult(leaveStockPlan, purchasePlan);
    }

    /// <summary>
    /// 全订购分配单项
    /// </summary>
    /// <param name="bulkOrder">批量订单</param>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分配结果</returns>
    private async Task<BulkOrderItemAssignResult> DoAllCustomizedAssignAsync(BulkOrder bulkOrder, BulkOrderItem bulkOrderItem, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = await _salesSpuRepository.GetWithDetailsAsync(bulkOrderItem.SalesSpuId, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException($"销售产品:{bulkOrderItem.SalesSpuId}不存在!");
        }

        string businessOrderType = nameof(BusinessOrderTypeEnum.BulkOrder);

        LeaveStockPlan? leaveStockPlan = await _leaveStockPlanRepository.GetWithItemsByRelationAsync(businessOrderType, bulkOrderItem.BulkOrderId, bulkOrderItem.Id, cancellationToken);
        if (leaveStockPlan is null)
        {
            leaveStockPlan = await _leaveStockPlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        PurchasePlan? purchasePlan = await _purchasePlanRepository.GetByRelationAsync(businessOrderType, bulkOrder.Id, bulkOrderItem.Id, cancellationToken);
        if (purchasePlan is null)
        {
            purchasePlan = await _purchasePlanFactory.CreateAsync(bulkOrder.ProductType, bulkOrder.StoreId, null, bulkOrder.CustomerGroupId, businessOrderType, bulkOrder.Id, bulkOrderItem.Id, bulkOrder.Number, bulkOrder.CustomerOrderNumber, bulkOrder.CustomerPONumber, bulkOrder.OrderRef, bulkOrderItem.Remark, cancellationToken);
        }

        var purchasePlanItems = new List<PurchasePlanItemData>();

        List<SalesSpuAssignItem> sortedAssignItems = salesSpu.SalesSpuAssignItems
            .OrderByDescending(x => x.IsPriorityCustomized)
            .ThenBy(x => x.Sequence)
            .ToList();

        Dictionary<long, string> spuCodes = await GetSpuCodesAsync(sortedAssignItems.Select(x => x.SpuId), cancellationToken);

        foreach (SalesSpuAssignItem assignItem in sortedAssignItems)
        {
            foreach (BulkOrderItemSalesSku salesSku in bulkOrderItem.BulkOrderItemSalesSkus)
            {
                if (!spuCodes.TryGetValue(assignItem.SpuId, out string? spuCode))
                {
                    continue;
                }

                string signature = Sku.CalculateSignature(spuCode, salesSku.SpecAttributes);
                Sku? sku = await _skuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
                if (sku is null)
                {
                    continue;
                }

                double otherQty = purchasePlanItems
                    .Where(x => AreEqual(sku.SpecAttributes, x.SpecAttributes))
                    .Sum(x => x.Qty);
                double noAssignQty = salesSku.Qty - otherQty;
                if (noAssignQty > 0)
                {
                    purchasePlanItems.Add(GetPurchasePlanItem(bulkOrderItem, sku, assignItem.WarehouseId, noAssignQty));
                }
            }
        }

        await _leaveStockPlanDomainService.SyncLeaveStockPlanItemsAsync(leaveStockPlan, null, cancellationToken);
        await _purchasePlanDomainService.SyncPurchasePlanItemsAsync(purchasePlan, purchasePlanItems, cancellationToken);

        return new BulkOrderItemAssignResult(leaveStockPlan, purchasePlan);
    }

    /// <summary>
    /// 构造出库计划项
    /// </summary>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="sku">产品Sku</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <returns>出库计划项数据</returns>
    private static LeaveStockPlanItemData GetLeaveStockPlanItem(BulkOrderItem bulkOrderItem, Sku sku, long warehouseId, double qty)
    {
        BulkOrderItemSalesSku? salesSku = bulkOrderItem.BulkOrderItemSalesSkus
            .FirstOrDefault(x => AreEqual(sku.SpecAttributes, x.SpecAttributes));
        if (salesSku is null || salesSku.Qty == 0)
        {
            throw new UserFriendlyException($"产品Sku:{sku.SpecAttributes?.ToSignature()}出库不允许超出下单范围!");
        }

        return new LeaveStockPlanItemData(salesSku.Id, bulkOrderItem.SalesSpuId, bulkOrderItem.SalesSpuCode, bulkOrderItem.CustomerSpuId, bulkOrderItem.CustomerSpuCode, sku.Id, warehouseId, qty, sku.SpecAttributes, salesSku.OtherAttributes);
    }

    /// <summary>
    /// 构造采购计划项
    /// </summary>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="sku">产品Sku</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <returns>采购计划项数据</returns>
    private static PurchasePlanItemData GetPurchasePlanItem(BulkOrderItem bulkOrderItem, Sku sku, long warehouseId, double qty)
    {
        BulkOrderItemSalesSku? salesSku = bulkOrderItem.BulkOrderItemSalesSkus
            .FirstOrDefault(x => AreEqual(sku.SpecAttributes, x.SpecAttributes));
        if (salesSku is null || salesSku.Qty == 0)
        {
            throw new UserFriendlyException($"产品Sku:{sku.SpecAttributes?.ToSignature()}订购不允许超出下单范围!");
        }

        return new PurchasePlanItemData(salesSku.Id, bulkOrderItem.SalesSpuId, bulkOrderItem.SalesSpuCode, bulkOrderItem.CustomerSpuId, bulkOrderItem.CustomerSpuCode, sku.Id, warehouseId, qty, sku.SpecAttributes, salesSku.OtherAttributes);
    }

    /// <summary>
    /// 比较两个属性字典是否相等
    /// </summary>
    /// <param name="left">左侧属性字典(可空)</param>
    /// <param name="right">右侧属性字典(可空)</param>
    /// <returns>相等返回 true</returns>
    private static bool AreEqual(SpecAttributeVO? left, SpecAttributeVO? right)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// 批量读取产品代码
    /// </summary>
    /// <param name="spuIds">产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品Id → 产品代码</returns>
    private async Task<Dictionary<long, string>> GetSpuCodesAsync(IEnumerable<long> spuIds, CancellationToken cancellationToken)
    {
        long[] ids = spuIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<long, string>();
        }

        List<Spu> spus = await _spuRepository.GetByIdsAsync(ids, cancellationToken);
        return spus.ToDictionary(x => x.Id, x => x.Code);
    }
}
