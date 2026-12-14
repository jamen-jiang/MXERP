using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 分配批量订单项命令(对应 Java AssignBulkOrderItemCommand)
/// </summary>
public sealed class AssignBulkOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AssignBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="leaveStockPlanSkuInfos">出库计划Sku行</param>
    /// <param name="purchasePlanSkuInfos">采购计划Sku行</param>
    public AssignBulkOrderItemCommand(long id, List<SkuInfoPayload>? leaveStockPlanSkuInfos, List<SkuInfoPayload>? purchasePlanSkuInfos)
    {
        Id = id;
        LeaveStockPlanSkuInfos = leaveStockPlanSkuInfos ?? [];
        PurchasePlanSkuInfos = purchasePlanSkuInfos ?? [];
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 出库计划Sku行
    /// </summary>
    public List<SkuInfoPayload> LeaveStockPlanSkuInfos { get; set; } = [];

    /// <summary>
    /// 采购计划Sku行
    /// </summary>
    public List<SkuInfoPayload> PurchasePlanSkuInfos { get; set; } = [];
}

/// <summary>
/// 分配批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class AssignBulkOrderItemCommandHandler : ICommandHandler<AssignBulkOrderItemCommand>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    private readonly IPurchasePlanRepository _purchasePlanRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    public AssignBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, ILeaveStockPlanRepository leaveStockPlanRepository, IPurchasePlanRepository purchasePlanRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task HandleAsync(AssignBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        List<SkuInfoData> leaveStockPlanSkuInfos = ToSkuInfoDataList(command.LeaveStockPlanSkuInfos);
        List<SkuInfoData> purchasePlanSkuInfos = ToSkuInfoDataList(command.PurchasePlanSkuInfos);

        BulkOrderItemAssignResult result = await _bulkOrderItemDomainService.AssignItemAsync(command.Id, leaveStockPlanSkuInfos, purchasePlanSkuInfos, cancellationToken);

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

    /// <summary>
    /// 载荷列表转领域契约列表
    /// </summary>
    /// <param name="payloads">Sku信息载荷列表</param>
    /// <returns>Sku信息数据列表</returns>
    private static List<SkuInfoData> ToSkuInfoDataList(IReadOnlyCollection<SkuInfoPayload> payloads)
    {
        return payloads.Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty)).ToList();
    }
}
