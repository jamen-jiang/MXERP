using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 查询批量订单项关联的出库计划与采购计划(对应 Java GetBulkOrderItemPlanByIdQuery)
/// </summary>
public sealed class GetBulkOrderItemPlanByIdQuery : IQuery<BulkOrderItemPlanDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetBulkOrderItemPlanByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public GetBulkOrderItemPlanByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 批量订单项关联计划(对应 Java 侧 common/contract/PlanResponse)
/// </summary>
public sealed class BulkOrderItemPlanDto
{
    /// <summary>
    /// 出库计划列表(可空)
    /// </summary>
    public List<LeaveStockPlanDto>? LeaveStockPlan { get; set; }

    /// <summary>
    /// 采购计划(可空)
    /// </summary>
    public PurchasePlanDto? PurchasePlan { get; set; }
}

/// <summary>
/// 查询批量订单项关联计划处理器
/// </summary>
[TransientService]
public sealed class GetBulkOrderItemPlanByIdQueryHandler : IQueryHandler<GetBulkOrderItemPlanByIdQuery, BulkOrderItemPlanDto>
{
    private readonly ILeaveStockPlanQueryService _leaveStockPlanQueryService;
    private readonly IPurchasePlanQueryService _purchasePlanQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockPlanQueryService">出库计划查询服务</param>
    /// <param name="purchasePlanQueryService">采购计划查询服务</param>
    public GetBulkOrderItemPlanByIdQueryHandler(ILeaveStockPlanQueryService leaveStockPlanQueryService, IPurchasePlanQueryService purchasePlanQueryService)
    {
        _leaveStockPlanQueryService = leaveStockPlanQueryService;
        _purchasePlanQueryService = purchasePlanQueryService;
    }

    /// <inheritdoc />
    public async Task<BulkOrderItemPlanDto> HandleAsync(GetBulkOrderItemPlanByIdQuery query, CancellationToken cancellationToken)
    {
        string relationType = nameof(BusinessOrderTypeEnum.BulkOrder);

        List<LeaveStockPlanDto> leaveStockPlans = await _leaveStockPlanQueryService.GetByRelationItemIdAsync(relationType, query.Id, cancellationToken);
        PurchasePlanDto? purchasePlan = await _purchasePlanQueryService.GetByRelationItemIdAsync(relationType, query.Id, cancellationToken);

        return new BulkOrderItemPlanDto
        {
            LeaveStockPlan = leaveStockPlans,
            PurchasePlan = purchasePlan,
        };
    }
}
