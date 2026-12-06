using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Contracts;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.Employees;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Domain.WorkSteps;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.LeaveStockBatches;

/// <summary>
/// 出库批次领域服务
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class LeaveStockBatchDomainService : ILeaveStockBatchDomainService
{
    private readonly ILeaveStockBatchRepository _leaveStockBatchRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IWorkStepRepository _workStepRepository;
    private readonly ILeaveStockBatchFactory _leaveStockBatchFactory;
    private readonly IPurchaseBatchRepository _purchaseBatchRepository;
    private readonly ISkuRepository _skuRepository;
    private readonly IPurchaseRequisitionOrderRepository _purchaseRequisitionOrderRepository;
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="leaveStockBatchFactory">出库批次工厂</param>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="purchaseRequisitionOrderRepository">申购单仓储</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    public LeaveStockBatchDomainService(ILeaveStockBatchRepository leaveStockBatchRepository, ISalesSpuRepository salesSpuRepository, IEmployeeRepository employeeRepository, IWorkStepRepository workStepRepository, ILeaveStockBatchFactory leaveStockBatchFactory, IPurchaseBatchRepository purchaseBatchRepository, ISkuRepository skuRepository, IPurchaseRequisitionOrderRepository purchaseRequisitionOrderRepository, ILeaveStockPlanRepository leaveStockPlanRepository, IBulkOrderRepository bulkOrderRepository, IBulkOrderItemRepository bulkOrderItemRepository)
    {
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _salesSpuRepository = salesSpuRepository;
        _employeeRepository = employeeRepository;
        _workStepRepository = workStepRepository;
        _leaveStockBatchFactory = leaveStockBatchFactory;
        _purchaseBatchRepository = purchaseBatchRepository;
        _skuRepository = skuRepository;
        _purchaseRequisitionOrderRepository = purchaseRequisitionOrderRepository;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatch> AddTrackingAsync(string number, long? workStepId, string? reason, long employeeId, long inDepartmentId, CancellationToken cancellationToken = default)
    {
        LeaveStockBatch? leaveStockBatch = await _leaveStockBatchRepository.GetByNumberAsync(number, cancellationToken);
        if (leaveStockBatch is null)
        {
            throw new UserFriendlyException("出库批次" + number + "不存在!");
        }

        if (leaveStockBatch.LeaveStockBatchWorkSteps.Count == 0)
        {
            throw new UserFriendlyException("出库批次" + number + "还未配置工序列表!");
        }

        Employee? employee = await _employeeRepository.FindAsync(employeeId, true, cancellationToken);
        if (employee is null)
        {
            throw new UserFriendlyException("出库批次" + number + "员工不存在!");
        }

        if (workStepId is not null && string.IsNullOrWhiteSpace(reason))
        {
            List<long> workStepIds = leaveStockBatch.LeaveStockBatchWorkSteps.Select(x => x.WorkStepId).ToList();
            List<WorkStep> workSteps = await _workStepRepository.GetListByIdsAsync(workStepIds, cancellationToken);
            WorkStep? workStep = workSteps.FirstOrDefault(x => x.Id == workStepId.Value);
            if (workStep is null)
            {
                throw new UserFriendlyException("出库批次" + number + "工序不存在!");
            }

            LeaveStockBatchTracking? leaveStockBatchTracking = leaveStockBatch.LeaveStockBatchTrackings.FirstOrDefault(x => x.WorkStepId == workStepId.Value);
            if (leaveStockBatchTracking is not null)
            {
                throw new UserFriendlyException("出库批次" + number + "工序 " + workStep.Name + " 重复录入!");
            }

            if (workStep.DepartmentId != employee.DepartmentId)
            {
                throw new UserFriendlyException("出库批次" + number + "不允许跨部门录入工序!");
            }

            List<WorkStep> aboveWorkSteps = workSteps.Where(x => x.Sequence < workStep.Sequence).OrderBy(x => x.Sequence).ToList();
            foreach (WorkStep aboveWorkStep in aboveWorkSteps)
            {
                LeaveStockBatchTracking? aboveOrderTracking = leaveStockBatch.LeaveStockBatchTrackings.FirstOrDefault(x => x.WorkStepId == aboveWorkStep.Id);
                if (aboveOrderTracking is null)
                {
                    throw new UserFriendlyException("出库批次" + number + "不允许跳过工序 " + aboveWorkStep.Name + " 录入!");
                }
            }

            leaveStockBatch.AddTracking(workStep.Id, employeeId, employee.DepartmentId, inDepartmentId);
        }
        else if (workStepId is null && !string.IsNullOrWhiteSpace(reason))
        {
            leaveStockBatch.AddTracking(reason, employeeId, employee.DepartmentId, inDepartmentId);
        }

        return leaveStockBatch;
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatch> SyncLeaveStockBatchWorkStepsAsync(long id, CancellationToken cancellationToken = default)
    {
        LeaveStockBatch? model = await _leaveStockBatchRepository.FindAsync(id, true, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("出库批次" + id + "不存在!");
        }

        LeaveStockBatchItem? first = model.LeaveStockBatchItems.FirstOrDefault();
        if (first is null)
        {
            return model;
        }

        long? salesSpuId = first.SalesSpuId;
        if (salesSpuId is not null)
        {
            SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId.Value, true, cancellationToken);
            if (salesSpu is null)
            {
                throw new UserFriendlyException("出库批次" + model.Number + "销售产品" + salesSpuId + "不存在!");
            }

            await SyncLeaveStockBatchWorkStepsAsync(model, salesSpu.SalesSpuWorkSteps.Select(x => x.WorkStepId), cancellationToken);
        }

        return model;
    }

    /// <inheritdoc />
    public async Task SyncLeaveStockBatchWorkStepsAsync(LeaveStockBatch leaveStockBatch, IEnumerable<long>? workStepIds, CancellationToken cancellationToken = default)
    {
        List<long> finalWorkStepIds = workStepIds is null ? [] : workStepIds.ToList();

        List<LeaveStockBatchWorkStep> toRemoves = leaveStockBatch.LeaveStockBatchWorkSteps.Where(a => !finalWorkStepIds.Contains(a.WorkStepId)).ToList();
        foreach (LeaveStockBatchWorkStep item in toRemoves)
        {
            leaveStockBatch.DeleteWorkStep(item.Id);
        }

        foreach (long workStepId in finalWorkStepIds)
        {
            WorkStep? workStep = await _workStepRepository.FindAsync(workStepId, true, cancellationToken);
            if (workStep is null)
            {
                throw new UserFriendlyException("工序 " + workStepId + "不存在!");
            }

            leaveStockBatch.AddWorkStep(workStepId);
        }
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GenerateFromPurchaseBatchAsync(long purchaseBatchId, string? remark, IReadOnlyCollection<SkuInfoData> skuInfos, CancellationToken cancellationToken = default)
    {
        PurchaseBatch? purchaseBatch = await _purchaseBatchRepository.FindAsync(purchaseBatchId, true, cancellationToken);
        if (purchaseBatch is null)
        {
            throw new UserFriendlyException("采购批次" + purchaseBatchId + "不存在!");
        }

        string? relationType = purchaseBatch.RelationType;
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder) && relationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch))
        {
            throw new UserFriendlyException("只允许关联类型为批量订单或出库批次的采购批次生成出库批次!");
        }

        long relationId = purchaseBatch.RelationId ?? 0;
        long? relationItemId = purchaseBatch.RelationItemId;
        string relationNumber = purchaseBatch.RelationNumber ?? string.Empty;
        LeaveStockBatch? sourceLeaveStockBatch = null;
        if (relationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch))
        {
            sourceLeaveStockBatch = await _leaveStockBatchRepository.FindAsync(relationId, true, cancellationToken);
            if (sourceLeaveStockBatch is null)
            {
                throw new UserFriendlyException("出库批次" + relationId + "不存在!");
            }

            relationId = sourceLeaveStockBatch.RelationId;
            relationItemId = sourceLeaveStockBatch.RelationItemId;
            relationNumber = sourceLeaveStockBatch.RelationNumber;
        }

        List<LeaveStockBatch> alreadyGeneratedLeaveStockBatches = await _leaveStockBatchRepository.GetListByPurchaseBatchIdAsync(purchaseBatch.Id, cancellationToken);

        long? salesSpuId = purchaseBatch.PurchaseBatchItems.Select(x => x.SalesSpuId).FirstOrDefault();
        if (salesSpuId is null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        List<long> skuIds = skuInfos.Select(x => x.SkuId).Distinct().ToList();
        List<Sku> skus = await _skuRepository.GetListByIdsAsync(skuIds, cancellationToken);
        List<long> spuIds = skus.Select(x => x.SpuId).Distinct().ToList();
        List<long> warehouseIds = skuInfos.Select(x => x.WarehouseId).Distinct().ToList();

        SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId.Value, true, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuId + "不存在!");
        }

        List<LeaveStockBatch> list = new List<LeaveStockBatch>();
        foreach (long spuId in spuIds)
        {
            List<long> skuIdsTemp = skus.Where(x => x.SpuId == spuId).Select(x => x.Id).ToList();
            foreach (long warehouseId in warehouseIds)
            {
                List<SkuInfoData> skuInfosTemp = skuInfos.Where(x => skuIdsTemp.Contains(x.SkuId) && x.WarehouseId == warehouseId).ToList();
                if (skuInfosTemp.Count == 0 || skuInfosTemp.Sum(x => x.Qty) <= 0)
                {
                    continue;
                }

                LeaveStockBatch model = await _leaveStockBatchFactory.CreateAsync(
                    purchaseBatch.ProductType,
                    null,
                    purchaseBatch.Id,
                    purchaseBatch.Number,
                    purchaseBatch.StoreId ?? 0,
                    purchaseBatch.CompanyId,
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    relationId,
                    relationItemId,
                    relationNumber,
                    purchaseBatch.RelationCustomerOrderNumber,
                    purchaseBatch.RelationCustomerPONumber,
                    purchaseBatch.RelationOrderRef,
                    remark,
                    cancellationToken);

                foreach (SalesSpuWorkStep workStep in salesSpu.SalesSpuWorkSteps)
                {
                    model.AddWorkStep(workStep.WorkStepId);
                }

                foreach (SkuInfoData item in skuInfosTemp)
                {
                    if (item.Qty <= 0)
                    {
                        continue;
                    }

                    Sku? sku = skus.FirstOrDefault(x => x.Id == item.SkuId);
                    if (sku is null)
                    {
                        throw new UserFriendlyException("产品Sku:" + item.SkuId + "不存在!");
                    }

                    PurchaseBatchItem? purchaseBatchItem = purchaseBatch.PurchaseBatchItems.FirstOrDefault(x => IsSameAttributes(x.SkuAttributes, sku.KeyAttributes));
                    if (purchaseBatchItem is null)
                    {
                        throw new UserFriendlyException("采购批次" + purchaseBatch.Number + "销售产品 " + salesSpu.Code + ":Sku " + SkuAttributeUtils.ToText(sku.KeyAttributes) + "不存在!");
                    }

                    long? relationItemSkuId;
                    if (relationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch))
                    {
                        LeaveStockBatchItem? leaveStockBatchItem = sourceLeaveStockBatch!.LeaveStockBatchItems.FirstOrDefault(x => IsSameAttributes(x.SkuAttributes, sku.KeyAttributes));
                        if (leaveStockBatchItem is null)
                        {
                            throw new UserFriendlyException("出库批次" + sourceLeaveStockBatch.Number + "销售产品 " + salesSpu.Code + ":Sku " + SkuAttributeUtils.ToText(sku.KeyAttributes) + "不存在!");
                        }

                        relationItemSkuId = leaveStockBatchItem.RelationItemId;
                    }
                    else
                    {
                        relationItemSkuId = purchaseBatchItem.RelationItemId;
                    }

                    double otherQty = list
                        .SelectMany(x => x.LeaveStockBatchItems)
                        .Where(x => IsSameAttributes(x.SkuAttributes, sku.KeyAttributes) && (x.SkuId != sku.Id || x.WarehouseId != warehouseId))
                        .Sum(x => x.Qty);

                    double alreadyQty = alreadyGeneratedLeaveStockBatches
                        .Where(x => x.Status == nameof(LeaveStockBatchStatusEnum.Pending))
                        .SelectMany(x => x.LeaveStockBatchItems)
                        .Where(x => IsSameAttributes(x.SkuAttributes, sku.KeyAttributes) && x.RelationItemId == relationItemSkuId)
                        .Sum(x => x.Qty);

                    double oweQty = purchaseBatchItem.Qty - purchaseBatchItem.LeaveStockQty;
                    if (oweQty - alreadyQty - otherQty < item.Qty)
                    {
                        throw new UserFriendlyException("采购批次" + purchaseBatch.Number + "销售产品 " + salesSpu.Code + ":Sku " + SkuAttributeUtils.ToText(sku.KeyAttributes) + "超出可生成数量!");
                    }

                    model.AddItem(
                        purchaseBatchItem.Id,
                        relationItemSkuId ?? 0,
                        purchaseBatchItem.SalesSpuId ?? 0,
                        purchaseBatchItem.SalesSpuCode ?? string.Empty,
                        purchaseBatchItem.CustomerSpuId,
                        purchaseBatchItem.CustomerSpuCode,
                        sku.SpuId,
                        item.SkuId,
                        item.WarehouseId,
                        item.Qty,
                        sku.KeyAttributes,
                        purchaseBatchItem.OtherAttributes);
                }

                if (model.Qty <= 0)
                {
                    throw new UserFriendlyException("采购批次" + purchaseBatch.Number + "销售产品 " + salesSpu.Code + ":生成出库批次数量不允许小于等于0!");
                }

                list.Add(model);
            }
        }

        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GenerateFromPurchaseBatchAsync(long purchaseBatchId, CancellationToken cancellationToken = default)
    {
        PurchaseBatch? purchaseBatch = await _purchaseBatchRepository.FindAsync(purchaseBatchId, true, cancellationToken);
        if (purchaseBatch is null)
        {
            throw new UserFriendlyException("采购批次" + purchaseBatchId + "不存在!");
        }

        string? relationType = purchaseBatch.RelationType;
        if (relationType != nameof(BusinessOrderTypeEnum.BulkOrder) && relationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch))
        {
            throw new UserFriendlyException("只允许关联类型为批量订单或出库批次的采购批次生成出库批次!");
        }

        long relationId = purchaseBatch.RelationId ?? 0;
        long? relationItemId = purchaseBatch.RelationItemId;
        string relationNumber = purchaseBatch.RelationNumber ?? string.Empty;
        LeaveStockBatch? sourceLeaveStockBatch = null;
        if (relationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch))
        {
            sourceLeaveStockBatch = await _leaveStockBatchRepository.FindAsync(relationId, true, cancellationToken);
            if (sourceLeaveStockBatch is null)
            {
                throw new UserFriendlyException("出库批次" + relationId + "不存在!");
            }

            relationId = sourceLeaveStockBatch.RelationId;
            relationItemId = sourceLeaveStockBatch.RelationItemId;
            relationNumber = sourceLeaveStockBatch.RelationNumber;
        }

        List<LeaveStockBatch> alreadyGeneratedLeaveStockBatches = await _leaveStockBatchRepository.GetListByPurchaseBatchIdAsync(purchaseBatch.Id, cancellationToken);

        long? salesSpuId = purchaseBatch.PurchaseBatchItems.Select(x => x.SalesSpuId).FirstOrDefault();
        if (salesSpuId is null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        List<long> spuIds = purchaseBatch.PurchaseBatchItems.Select(x => x.SpuId).Distinct().ToList();
        List<long> warehouseIds = purchaseBatch.PurchaseBatchItems.Select(x => x.WarehouseId).Distinct().ToList();

        SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId.Value, true, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuId + "不存在!");
        }

        List<LeaveStockBatch> list = new List<LeaveStockBatch>();
        foreach (long spuId in spuIds)
        {
            foreach (long warehouseId in warehouseIds)
            {
                List<PurchaseBatchItem> purchaseBatchItems = purchaseBatch.PurchaseBatchItems.Where(x => x.SpuId == spuId && x.WarehouseId == warehouseId).ToList();
                if (purchaseBatchItems.Count == 0 || purchaseBatchItems.Sum(x => x.Qty - x.LeaveStockQty) <= 0)
                {
                    continue;
                }

                LeaveStockBatch model = await _leaveStockBatchFactory.CreateAsync(
                    purchaseBatch.ProductType,
                    null,
                    purchaseBatch.Id,
                    purchaseBatch.Number,
                    purchaseBatch.StoreId ?? 0,
                    purchaseBatch.CompanyId,
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    relationId,
                    relationItemId,
                    relationNumber,
                    purchaseBatch.RelationCustomerOrderNumber,
                    purchaseBatch.RelationCustomerPONumber,
                    purchaseBatch.RelationOrderRef,
                    purchaseBatch.PurchaseOrderNumber,
                    cancellationToken);

                foreach (SalesSpuWorkStep workStep in salesSpu.SalesSpuWorkSteps)
                {
                    model.AddWorkStep(workStep.WorkStepId);
                }

                foreach (PurchaseBatchItem item in purchaseBatchItems)
                {
                    long? relationItemSkuId;
                    if (relationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch))
                    {
                        LeaveStockBatchItem? leaveStockBatchItem = sourceLeaveStockBatch!.LeaveStockBatchItems.FirstOrDefault(x => IsSameAttributes(x.SkuAttributes, item.SkuAttributes));
                        if (leaveStockBatchItem is null)
                        {
                            throw new UserFriendlyException("出库批次" + sourceLeaveStockBatch.Number + "销售产品 " + salesSpu.Code + ":Sku " + SkuAttributeUtils.ToText(item.SkuAttributes) + "不存在!");
                        }

                        relationItemSkuId = leaveStockBatchItem.RelationItemId;
                    }
                    else
                    {
                        relationItemSkuId = item.RelationItemId;
                    }

                    double otherQty = list
                        .SelectMany(x => x.LeaveStockBatchItems)
                        .Where(x => IsSameAttributes(x.SkuAttributes, item.SkuAttributes) && (x.SkuId != item.SkuId || x.WarehouseId != item.WarehouseId))
                        .Sum(x => x.Qty);

                    double alreadyQty = alreadyGeneratedLeaveStockBatches
                        .Where(x => x.Status == nameof(LeaveStockBatchStatusEnum.Pending))
                        .SelectMany(x => x.LeaveStockBatchItems)
                        .Where(x => IsSameAttributes(x.SkuAttributes, item.SkuAttributes) && x.RelationItemId == relationItemSkuId)
                        .Sum(x => x.Qty);

                    double qty = item.Qty - item.LeaveStockQty - alreadyQty - otherQty;
                    if (qty <= 0)
                    {
                        continue;
                    }

                    model.AddItem(
                        item.Id,
                        relationItemSkuId ?? 0,
                        item.SalesSpuId ?? 0,
                        item.SalesSpuCode ?? string.Empty,
                        item.CustomerSpuId,
                        item.CustomerSpuCode,
                        item.SpuId,
                        item.SkuId,
                        item.WarehouseId,
                        qty,
                        item.SkuAttributes,
                        item.OtherAttributes);
                }

                if (model.Qty <= 0)
                {
                    throw new UserFriendlyException("采购批次" + purchaseBatch.Number + "销售产品 " + salesSpu.Code + ":生成出库批次数量不允许小于等于0!");
                }

                list.Add(model);
            }
        }

        return list;
    }

    /// <inheritdoc />
    public async Task UpdateLeaveStockQtyAsync(LeaveStockBatch leaveStockBatch, long itemId, double qty, long userId, string userName, CancellationToken cancellationToken = default)
    {
        // 跨聚合规则: 本次操作如果冲销到零, 且该批次仍有关联采购批次, 则不允许
        bool isReversalToZero = leaveStockBatch.LeaveStockQty + qty == 0;
        if (isReversalToZero)
        {
            bool isExist = await _purchaseBatchRepository.IsExistByRelationAsync(nameof(BusinessOrderTypeEnum.LeaveStockBatch), leaveStockBatch.Id, cancellationToken);
            if (isExist)
            {
                throw new UserFriendlyException("冲销全部数量必须取消对应采购批次!");
            }
        }

        leaveStockBatch.UpdateLeaveStockQty(itemId, qty, userId, userName);
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatch?> GenerateFromCheckPurchaseRequisitionOrderAsync(long purchaseRequisitionOrderId, CancellationToken cancellationToken = default)
    {
        PurchaseRequisitionOrder? purchaseRequisitionOrder = await _purchaseRequisitionOrderRepository.FindAsync(purchaseRequisitionOrderId, false, cancellationToken);
        if (purchaseRequisitionOrder is null)
        {
            throw new UserFriendlyException("申购单" + purchaseRequisitionOrderId + "不存在!");
        }

        LeaveStockPlan? plan = await _leaveStockPlanRepository.GetByRelationAsync(nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder), purchaseRequisitionOrderId, null, cancellationToken);
        if (plan is null || plan.LeaveStockPlanItems.Count == 0)
        {
            return null;
        }

        LeaveStockBatch model = await _leaveStockBatchFactory.CreateAsync(
            plan.ProductType,
            plan.Id,
            null,
            null,
            plan.DepartmentId ?? 0,
            plan.CompanyId,
            plan.RelationType,
            plan.RelationId,
            plan.RelationNumber,
            plan.Remark,
            cancellationToken);

        foreach (LeaveStockPlanItem item in plan.LeaveStockPlanItems)
        {
            model.AddItem(null, item.RelationItemId, item.SpuId, item.SkuId, item.WarehouseId, item.Qty, item.SkuAttributes, item.OtherAttributes);
        }

        return model;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GenerateFromBulkOrderItemAsync(long bulkOrderItemId, CancellationToken cancellationToken = default)
    {
        BulkOrderItem? bulkOrderItem = await _bulkOrderItemRepository.FindAsync(bulkOrderItemId, false, cancellationToken);
        if (bulkOrderItem is null)
        {
            throw new UserFriendlyException("批量订单项" + bulkOrderItemId + "不存在!");
        }

        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(bulkOrderItem.BulkOrderId, false, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException("批量订单" + bulkOrderItem.BulkOrderId + "不存在!");
        }

        if (bulkOrder.Status == nameof(BulkOrderStatusEnum.Canceled))
        {
            throw new UserFriendlyException("批量订单" + bulkOrder.Number + "已取消不允许生成出库批次!");
        }

        bool isExist = await _leaveStockBatchRepository.IsExistByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), bulkOrderItem.BulkOrderId, bulkOrderItem.Id, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException("批量订单项" + bulkOrderItemId + "已生成出库批次!");
        }

        List<LeaveStockBatch> list = [];
        LeaveStockPlan? plan = await _leaveStockPlanRepository.GetByRelationAsync(nameof(BusinessOrderTypeEnum.BulkOrder), bulkOrderItem.BulkOrderId, bulkOrderItem.Id, cancellationToken);
        if (plan is null || plan.LeaveStockPlanItems.Count == 0)
        {
            return list;
        }

        List<SpuWarehouseKey> spuWarehouses = plan.LeaveStockPlanItems
            .Select(x => new SpuWarehouseKey(x.SpuId, x.WarehouseId))
            .Distinct()
            .ToList();

        foreach (SpuWarehouseKey spuWarehouse in spuWarehouses)
        {
            LeaveStockBatch model = await _leaveStockBatchFactory.CreateAsync(
                plan.ProductType,
                plan.Id,
                null,
                null,
                plan.StoreId ?? 0,
                plan.CompanyId,
                plan.RelationType,
                plan.RelationId,
                plan.RelationItemId,
                plan.RelationNumber,
                plan.RelationCustomerOrderNumber,
                plan.RelationCustomerPONumber,
                plan.RelationOrderRef,
                plan.Remark,
                cancellationToken);

            List<LeaveStockPlanItem> leaveStockPlanItems = plan.LeaveStockPlanItems
                .Where(x => x.SpuId == spuWarehouse.SpuId && x.WarehouseId == spuWarehouse.WarehouseId)
                .ToList();

            if (leaveStockPlanItems.Count > 0)
            {
                long? salesSpuId = leaveStockPlanItems[0].SalesSpuId;
                if (salesSpuId is not null)
                {
                    SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId.Value, true, cancellationToken);
                    if (salesSpu is null)
                    {
                        throw new UserFriendlyException("销售产品" + salesSpuId + "不存在!");
                    }

                    foreach (SalesSpuWorkStep workStep in salesSpu.SalesSpuWorkSteps)
                    {
                        model.AddWorkStep(workStep.WorkStepId);
                    }
                }
            }

            foreach (LeaveStockPlanItem item in leaveStockPlanItems)
            {
                model.AddItem(null, item.RelationItemId, item.SalesSpuId ?? 0, item.SalesSpuCode ?? string.Empty, item.CustomerSpuId, item.CustomerSpuCode, item.SpuId, item.SkuId, item.WarehouseId, item.Qty, item.SkuAttributes, item.OtherAttributes);
            }

            list.Add(model);
        }

        return list;
    }

    /// <summary>
    /// 产品 + 仓库去重键
    /// </summary>
    /// <param name="SpuId">产品Id</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record SpuWarehouseKey(long SpuId, long WarehouseId);

    /// <summary>
    /// 判断两组属性是否相同
    /// </summary>
    /// <param name="left">属性值1（可空）</param>
    /// <param name="right">属性值2（可空）</param>
    /// <returns>相同返回 true</returns>
    /// <inheritdoc />
    private static bool IsSameAttributes(SortedDictionary<string, object?>? left, SortedDictionary<string, object?>? right)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }

        if (left.Count != right.Count)
        {
            return false;
        }

        foreach (KeyValuePair<string, object?> pair in left)
        {
            if (!right.TryGetValue(pair.Key, out object? value))
            {
                return false;
            }

            if (!string.Equals(pair.Value?.ToString(), value?.ToString(), StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }
}
