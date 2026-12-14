using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 申购单全部定制命令(对应 Java AllCustomizedPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class AllCustomizedPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public AllCustomizedPurchaseRequisitionOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 申购单全部定制命令处理器
/// </summary>
[TransientService]
public sealed class AllCustomizedPurchaseRequisitionOrderCommandHandler : ICommandHandler<AllCustomizedPurchaseRequisitionOrderCommand>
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
    public AllCustomizedPurchaseRequisitionOrderCommandHandler(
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
    public async Task HandleAsync(AllCustomizedPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseRequisitionOrderAssignResult result = await _domainService.AllCustomizedAssignAsync(command.Id, cancellationToken);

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
