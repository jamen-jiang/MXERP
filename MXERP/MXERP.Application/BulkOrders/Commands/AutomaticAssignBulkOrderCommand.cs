using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 自动分配批量订单项命令(对应 Java AutomaticAssignBulkOrderCommand)
/// </summary>
public sealed class AutomaticAssignBulkOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AutomaticAssignBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public AutomaticAssignBulkOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 自动分配批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class AutomaticAssignBulkOrderCommandHandler : ICommandHandler<AutomaticAssignBulkOrderCommand>
{
    private readonly IBulkOrderItemDomainService _bulkOrderItemDomainService;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly ILeaveStockPlanRepository _leaveStockPlanRepository;
    private readonly IPurchasePlanRepository _purchasePlanRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemDomainService">批量订单项领域服务</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    public AutomaticAssignBulkOrderCommandHandler(
        IBulkOrderItemDomainService bulkOrderItemDomainService,
        IBulkOrderItemRepository bulkOrderItemRepository,
        ILeaveStockPlanRepository leaveStockPlanRepository,
        IPurchasePlanRepository purchasePlanRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(AutomaticAssignBulkOrderCommand command, CancellationToken cancellationToken = default)
    {
        List<BulkOrderItem> items = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(command.Id, cancellationToken);

        foreach (BulkOrderItem item in items)
        {
            BulkOrderItemAssignResult result = await _bulkOrderItemDomainService.AutomaticAssignItemAsync(item, cancellationToken);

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

            await _bulkOrderItemRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }
    }
}
