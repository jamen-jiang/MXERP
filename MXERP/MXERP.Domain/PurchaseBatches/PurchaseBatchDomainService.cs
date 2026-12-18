using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.PurchaseBatches;

/// <summary>
/// 采购批次领域服务, 负责按业务单据生成采购批次与弃审
/// </summary>
[ScopedService]
public class PurchaseBatchDomainService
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
    /// 出库批次仓储
    /// </summary>
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    /// <summary>
    /// 采购批次仓储
    /// </summary>
    private readonly IPurchaseBatchRepository _purchaseBatchRepository;
    /// <summary>
    /// 产品Sku仓储
    /// </summary>
    private readonly ISkuRepository _skuRepository;
    /// <summary>
    /// 采购计划仓储
    /// </summary>
    private readonly IPurchasePlanRepository _purchasePlanRepository;
    /// <summary>
    /// 申购单仓储
    /// </summary>
    private readonly IPurchaseRequisitionOrderRepository _purchaseRequisitionOrderRepository;
    /// <summary>
    /// 采购批次工厂
    /// </summary>
    private readonly PurchaseBatchFactory _purchaseBatchFactory;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    /// <param name="purchaseRequisitionOrderRepository">申购单仓储</param>
    /// <param name="purchaseBatchFactory">采购批次工厂</param>
    public PurchaseBatchDomainService(IBulkOrderRepository bulkOrderRepository, IBulkOrderItemRepository bulkOrderItemRepository, ILeaveStockBatchRepository leaveStockBatchRepository, IPurchaseBatchRepository purchaseBatchRepository, ISkuRepository skuRepository, IPurchasePlanRepository purchasePlanRepository, IPurchaseRequisitionOrderRepository purchaseRequisitionOrderRepository, PurchaseBatchFactory purchaseBatchFactory)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _purchaseBatchRepository = purchaseBatchRepository;
        _skuRepository = skuRepository;
        _purchasePlanRepository = purchasePlanRepository;
        _purchaseRequisitionOrderRepository = purchaseRequisitionOrderRepository;
        _purchaseBatchFactory = purchaseBatchFactory;
    }

    /// <summary>
    /// 从审核申购单生成采购批次
    /// </summary>
    /// <param name="purchaseRequisitionOrderId">申购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次, 无采购计划时返回 null</returns>
    public async Task<PurchaseBatch?> GenerateFromCheckPurchaseRequisitionOrderAsync(long purchaseRequisitionOrderId, CancellationToken cancellationToken = default)
    {
        PurchaseRequisitionOrder? purchaseRequisitionOrder = await _purchaseRequisitionOrderRepository.FindAsync(purchaseRequisitionOrderId, cancellationToken);
        if (purchaseRequisitionOrder is null)
        {
            throw new UserFriendlyException($"申购单{purchaseRequisitionOrderId}不存在!");
        }

        PurchasePlan? plan = await _purchasePlanRepository.GetByRelationAsync(nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder), purchaseRequisitionOrderId, null, cancellationToken);
        if (plan is null || plan.PurchasePlanItems.Count == 0)
        {
            return null;
        }

        PurchaseBatch model = await _purchaseBatchFactory.CreateAsync(plan.ProductType, plan.Id, plan.DepartmentId ?? 0, plan.CompanyId, plan.RelationType, plan.RelationId, plan.RelationNumber, plan.Remark, cancellationToken);

        foreach (PurchasePlanItem item in plan.PurchasePlanItems)
        {
            model.AddItem(item.RelationItemId, item.SpuId, item.SkuId, item.WarehouseId, item.Qty, item.SpecAttributes, item.OtherAttributes);
        }

        return model;
    }

    /// <summary>
    /// 从批量订单项生成采购批次
    /// </summary>
    /// <param name="bulkOrderItemId">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次列表(无采购计划时返回空列表)</returns>
    public async Task<List<PurchaseBatch>> GenerateFromBulkOrderItemAsync(long bulkOrderItemId, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? bulkOrderItem = await _bulkOrderItemRepository.FindAsync(bulkOrderItemId, cancellationToken);
        if (bulkOrderItem is null)
        {
            throw new UserFriendlyException($"批量订单项{bulkOrderItemId}不存在!");
        }

        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderItem.BulkOrderId, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException($"批量订单{bulkOrderItem.BulkOrderId}不存在!");
        }

        if (bulkOrder.Status == nameof(BulkOrderStatusEnum.Canceled))
        {
            throw new UserFriendlyException($"批量订单{bulkOrder.Number}已取消不允许生成采购批次!");
        }

        bool isExist = await _purchaseBatchRepository.IsExistByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), bulkOrderItem.BulkOrderId, bulkOrderItem.Id, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException($"批量订单项{bulkOrderItemId}已生成采购批次!");
        }

        var list = new List<PurchaseBatch>();

        PurchasePlan? plan = await _purchasePlanRepository.GetByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), bulkOrderItem.BulkOrderId, bulkOrderItem.Id, cancellationToken);
        if (plan is null || plan.PurchasePlanItems.Count == 0)
        {
            return list;
        }

        List<SpuWarehouse> spuWarehouses = plan.PurchasePlanItems
            .Select(x => new SpuWarehouse(x.SpuId, x.WarehouseId))
            .Distinct()
            .ToList();

        foreach (SpuWarehouse spuWarehouse in spuWarehouses)
        {
            PurchaseBatch model = await _purchaseBatchFactory.CreateAsync(plan.ProductType, plan.Id, plan.StoreId ?? 0, plan.CustomerGroupId, plan.RelationType, plan.RelationId, plan.RelationItemId, plan.RelationNumber, plan.RelationCustomerOrderNumber, plan.RelationCustomerPONumber, plan.RelationOrderRef, plan.Remark, cancellationToken);

            List<PurchasePlanItem> purchasePlanItems = plan.PurchasePlanItems
                .Where(x => x.SpuId == spuWarehouse.SpuId && x.WarehouseId == spuWarehouse.WarehouseId)
                .ToList();

            foreach (PurchasePlanItem item in purchasePlanItems)
            {
                model.AddItem(item.RelationItemId, item.SalesSpuId ?? 0, item.SalesSpuCode ?? string.Empty, item.CustomerSpuId, item.CustomerSpuCode, item.SpuId, item.SkuId, item.WarehouseId, item.Qty, item.SpecAttributes, item.OtherAttributes);
            }

            list.Add(model);
        }

        return list;
    }

    /// <summary>
    /// 从出库批次生成采购批次
    /// </summary>
    /// <param name="leaveStockBatchId">出库批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次列表</returns>
    public async Task<List<PurchaseBatch>> GenerateFromLeaveStockBatchAsync(long leaveStockBatchId, CancellationToken cancellationToken = default)
    {
        var list = new List<PurchaseBatch>();

        LeaveStockBatch? leaveStockBatch = await _leaveStockBatchRepository.FindAsync(leaveStockBatchId, cancellationToken);
        if (leaveStockBatch is null)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        if (leaveStockBatch.PurchaseBatchId is not null)
        {
            return list;
        }

        List<PurchaseBatch> alreadyGeneratePurchaseBatches = await _purchaseBatchRepository.GetListByRelationAsync(nameof(BusinessOrderTypeEnum.LeaveStockBatch), leaveStockBatchId, cancellationToken);

        if (leaveStockBatch.ProductType == nameof(ProductTypeEnum.Accessory))
        {
            PurchaseBatch model = await _purchaseBatchFactory.CreateAsync(nameof(ProductTypeEnum.Accessory), null, leaveStockBatch.DepartmentId ?? 0, leaveStockBatch.CompanyId, nameof(BusinessOrderTypeEnum.LeaveStockBatch), leaveStockBatchId, leaveStockBatch.Number, leaveStockBatch.Remark, cancellationToken);

            foreach (LeaveStockBatchItem item in leaveStockBatch.LeaveStockBatchItems)
            {
                Sku? sku = await _skuRepository.FindAsync(item.SkuId, cancellationToken);
                if (sku is null)
                {
                    throw new UserFriendlyException($"产品Sku {item.SkuId}不存在!");
                }

                double alreadyQty = alreadyGeneratePurchaseBatches
                    .SelectMany(x => x.PurchaseBatchItems)
                    .Where(x => x.SkuId == item.SkuId && x.WarehouseId == item.WarehouseId && x.RelationItemId == item.Id)
                    .Sum(x => x.Qty);

                double qty = item.Qty - item.LeaveStockQty - alreadyQty;
                if (qty < 0)
                {
                    throw new UserFriendlyException($"出库批次{leaveStockBatch.Number}已超出可采购数量,请取消对应采购批次!");
                }

                model.AddItem(item.Id, sku.SpuId, item.SkuId, item.WarehouseId, qty, sku.SpecAttributes, item.OtherAttributes);
            }

            if (model.Qty > 0)
            {
                list.Add(model);
            }

            return list;
        }

        List<SpuWarehouse> spuWarehouses = leaveStockBatch.LeaveStockBatchItems
            .Select(x => new SpuWarehouse(x.SpuId, x.WarehouseId))
            .Distinct()
            .ToList();

        foreach (SpuWarehouse spuWarehouse in spuWarehouses)
        {
            PurchaseBatch model = await _purchaseBatchFactory.CreateAsync(leaveStockBatch.ProductType, null, leaveStockBatch.StoreId ?? 0, leaveStockBatch.CustomerGroupId, nameof(BusinessOrderTypeEnum.LeaveStockBatch), leaveStockBatchId, null, leaveStockBatch.Number, leaveStockBatch.RelationCustomerOrderNumber, leaveStockBatch.RelationCustomerPONumber, leaveStockBatch.RelationOrderRef, leaveStockBatch.Remark, cancellationToken);

            List<LeaveStockBatchItem> leaveStockBatchItems = leaveStockBatch.LeaveStockBatchItems
                .Where(x => x.SpuId == spuWarehouse.SpuId && x.WarehouseId == spuWarehouse.WarehouseId)
                .ToList();

            foreach (LeaveStockBatchItem item in leaveStockBatchItems)
            {
                Sku? sku = await _skuRepository.FindAsync(item.SkuId, cancellationToken);
                if (sku is null)
                {
                    throw new UserFriendlyException($"产品Sku {item.SkuId}不存在!");
                }

                double alreadyQty = alreadyGeneratePurchaseBatches
                    .SelectMany(x => x.PurchaseBatchItems)
                    .Where(x => x.SkuId == item.SkuId && x.WarehouseId == item.WarehouseId && x.RelationItemId == item.Id)
                    .Sum(x => x.Qty);

                double qty = item.Qty - item.LeaveStockQty - alreadyQty;
                if (qty < 0)
                {
                    throw new UserFriendlyException($"出库批次{leaveStockBatch.Number}已超出可采购数量,请取消对应采购批次!");
                }

                model.AddItem(item.Id, item.SalesSpuId ?? 0, item.SalesSpuCode ?? string.Empty, item.CustomerSpuId, item.CustomerSpuCode, sku.SpuId, item.SkuId, item.WarehouseId, qty, sku.SpecAttributes, item.OtherAttributes);
            }

            if (model.Qty > 0)
            {
                list.Add(model);
            }
        }

        return list;
    }

    /// <summary>
    /// 弃审采购批次
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次</returns>
    public async Task<PurchaseBatch> UnCheckAsync(long id, string? remark, CancellationToken cancellationToken = default)
    {
        PurchaseBatch? model = await _purchaseBatchRepository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("采购批次不存在!");
        }

        bool hasLeaveStockBatch = await _leaveStockBatchRepository.IsExistByPurchaseBatchIdAsync(model.Id, cancellationToken);
        if (hasLeaveStockBatch)
        {
            throw new UserFriendlyException($"采购批次{model.Number}已生成出库批次,不允许弃审!");
        }

        model.UnCheck(remark);
        return model;
    }

    /// <summary>
    /// SPU + 仓库组合(用于去重)
    /// </summary>
    /// <param name="SpuId">产品Id</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record SpuWarehouse(long SpuId, long WarehouseId);
}
