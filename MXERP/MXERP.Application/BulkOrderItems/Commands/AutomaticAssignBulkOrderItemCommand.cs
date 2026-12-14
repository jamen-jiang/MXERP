using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 自动分配批量订单项命令(对应 Java AutomaticAssignBulkOrderItemCommand)
/// </summary>
public sealed class AutomaticAssignBulkOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AutomaticAssignBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public AutomaticAssignBulkOrderItemCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 自动分配批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class AutomaticAssignBulkOrderItemCommandHandler : ICommandHandler<AutomaticAssignBulkOrderItemCommand>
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
    public AutomaticAssignBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, ILeaveStockPlanRepository leaveStockPlanRepository, IPurchasePlanRepository purchasePlanRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task HandleAsync(AutomaticAssignBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        BulkOrderItemAssignResult result = await _bulkOrderItemDomainService.AutomaticAssignItemAsync(command.Id, cancellationToken);
        await BulkOrderItemPlanSaver.SaveAsync(_leaveStockPlanRepository, _purchasePlanRepository, result, cancellationToken);
    }
}

/// <summary>
/// 计划保存助手: 出库计划 / 采购计划按 Id 判定新增或修改
/// </summary>
internal static class BulkOrderItemPlanSaver
{
    /// <summary>
    /// 保存分配结果中的两个计划
    /// </summary>
    /// <param name="leaveStockPlanRepository">出库计划仓储</param>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    /// <param name="result">分配结果</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public static async Task SaveAsync(ILeaveStockPlanRepository leaveStockPlanRepository, IPurchasePlanRepository purchasePlanRepository, BulkOrderItemAssignResult result, CancellationToken cancellationToken = default)
    {
        if (result.LeaveStockPlan.Id == 0)
        {
            await leaveStockPlanRepository.InsertAsync(result.LeaveStockPlan, autoSave: true, cancellationToken);
        }
        else
        {
            await leaveStockPlanRepository.UpdateAsync(result.LeaveStockPlan, autoSave: true, cancellationToken);
        }

        if (result.PurchasePlan.Id == 0)
        {
            await purchasePlanRepository.InsertAsync(result.PurchasePlan, autoSave: true, cancellationToken);
        }
        else
        {
            await purchasePlanRepository.UpdateAsync(result.PurchasePlan, autoSave: true, cancellationToken);
        }
    }
}
