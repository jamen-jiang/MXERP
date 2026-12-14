using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 查询申购单关联的出库计划与采购计划
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPurchaseRequisitionOrderPlanByIdQuery。
/// </remarks>
public sealed class GetPurchaseRequisitionOrderPlanByIdQuery : IQuery<PurchaseRequisitionOrderPlanDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public GetPurchaseRequisitionOrderPlanByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 申购单关联计划
/// </summary>
/// <remarks>
/// 对应 Java 侧 common/contract/PlanResponse。
/// </remarks>
public sealed class PurchaseRequisitionOrderPlanDto
{
    /// <summary>
    /// 出库计划列表（可空）
    /// </summary>
    public List<LeaveStockPlanDto>? LeaveStockPlan { get; set; }

    /// <summary>
    /// 采购计划（可空）
    /// </summary>
    public PurchasePlanDto? PurchasePlan { get; set; }
}

/// <summary>
/// 查询申购单关联计划处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseRequisitionOrderPlanByIdQueryHandler
    : IQueryHandler<GetPurchaseRequisitionOrderPlanByIdQuery, PurchaseRequisitionOrderPlanDto>
{
    private readonly ILeaveStockPlanQueryService _leaveStockPlanQueryService;
    private readonly IPurchasePlanQueryService _purchasePlanQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockPlanQueryService">出库计划查询服务</param>
    /// <param name="purchasePlanQueryService">采购计划查询服务</param>
    public GetPurchaseRequisitionOrderPlanByIdQueryHandler(
        ILeaveStockPlanQueryService leaveStockPlanQueryService,
        IPurchasePlanQueryService purchasePlanQueryService)
    {
        _leaveStockPlanQueryService = leaveStockPlanQueryService;
        _purchasePlanQueryService = purchasePlanQueryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequisitionOrderPlanDto> HandleAsync(
        GetPurchaseRequisitionOrderPlanByIdQuery query,
        CancellationToken cancellationToken)
    {
        string relationType = nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder);

        List<LeaveStockPlanDto> leaveStockPlans = await _leaveStockPlanQueryService.GetByRelationItemIdAsync(relationType, query.Id, cancellationToken);
        PurchasePlanDto? purchasePlan = await _purchasePlanQueryService.GetByRelationItemIdAsync(relationType, query.Id, cancellationToken);

        return new PurchaseRequisitionOrderPlanDto
        {
            LeaveStockPlan = leaveStockPlans,
            PurchasePlan = purchasePlan,
        };
    }
}
