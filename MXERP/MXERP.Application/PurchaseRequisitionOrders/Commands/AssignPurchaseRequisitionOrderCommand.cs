using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 申购单手动分配命令(对应 Java AssignPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class AssignPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrderId">申购单Id</param>
    /// <param name="leaveStockPlanSkuInfos">出库计划产品列表</param>
    /// <param name="purchasePlanSkuInfos">采购计划产品列表</param>
    public AssignPurchaseRequisitionOrderCommand(
        long purchaseRequisitionOrderId,
        List<SkuInfoPayload> leaveStockPlanSkuInfos,
        List<SkuInfoPayload> purchasePlanSkuInfos)
    {
        PurchaseRequisitionOrderId = purchaseRequisitionOrderId;
        LeaveStockPlanSkuInfos = leaveStockPlanSkuInfos ?? [];
        PurchasePlanSkuInfos = purchasePlanSkuInfos ?? [];
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long PurchaseRequisitionOrderId { get; private set; }

    /// <summary>
    /// 出库计划产品列表
    /// </summary>
    public List<SkuInfoPayload> LeaveStockPlanSkuInfos { get; private set; }

    /// <summary>
    /// 采购计划产品列表
    /// </summary>
    public List<SkuInfoPayload> PurchasePlanSkuInfos { get; private set; }
}

/// <summary>
/// 申购单手动分配命令处理器
/// </summary>
[TransientService]
public sealed class AssignPurchaseRequisitionOrderCommandHandler : ICommandHandler<AssignPurchaseRequisitionOrderCommand>
{
    private readonly IPurchaseRequisitionOrderDomainService _domainService;
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    private readonly IPurchasePlanRepository _purchasePlanRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">申购单领域服务</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    public AssignPurchaseRequisitionOrderCommandHandler(
        IPurchaseRequisitionOrderDomainService domainService,
        ILeaveStockPlanRepository leaveStockPlanRepository,
        IPurchasePlanRepository purchasePlanRepository)
    {
        _domainService = domainService;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseRequisitionOrder, "command.Id")]
    public async Task HandleAsync(AssignPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        List<SkuInfoData> leaveStockPlanSkuInfos = command.LeaveStockPlanSkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        List<SkuInfoData> purchasePlanSkuInfos = command.PurchasePlanSkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        PurchaseRequisitionOrderAssignResult result = await _domainService.AssignAsync(
            command.PurchaseRequisitionOrderId,
            leaveStockPlanSkuInfos,
            purchasePlanSkuInfos,
            cancellationToken);

        if (result.LeaveStockPlan.Id == 0)
        {
            await _leaveStockPlanRepository.InsertAsync(result.LeaveStockPlan, autoSave: true, cancellationToken);
        }
        else
        {
            await _leaveStockPlanRepository.UpdateAsync(result.LeaveStockPlan, autoSave: true, cancellationToken);
        }

        if (result.PurchasePlan.Id == 0)
        {
            await _purchasePlanRepository.InsertAsync(result.PurchasePlan, autoSave: true, cancellationToken);
        }
        else
        {
            await _purchasePlanRepository.UpdateAsync(result.PurchasePlan, autoSave: true, cancellationToken);
        }
    }
}
