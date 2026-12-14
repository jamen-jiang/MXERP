using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.PurchasePlans;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Commands;

/// <summary>
/// 全订购分配批量订单项命令(对应 Java AllCustomizedBulkOrderItemCommand)
/// </summary>
public sealed class AllCustomizedBulkOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AllCustomizedBulkOrderItemCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    public AllCustomizedBulkOrderItemCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单项Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 全订购分配批量订单项命令处理器
/// </summary>
[TransientService]
public sealed class AllCustomizedBulkOrderItemCommandHandler : ICommandHandler<AllCustomizedBulkOrderItemCommand>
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
    public AllCustomizedBulkOrderItemCommandHandler(IBulkOrderItemDomainService bulkOrderItemDomainService, ILeaveStockPlanRepository leaveStockPlanRepository, IPurchasePlanRepository purchasePlanRepository)
    {
        _bulkOrderItemDomainService = bulkOrderItemDomainService;
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrderItem, "command.Id")]
    public async Task HandleAsync(AllCustomizedBulkOrderItemCommand command, CancellationToken cancellationToken)
    {
        BulkOrderItemAssignResult result = await _bulkOrderItemDomainService.AllCustomizedAssignItemAsync(command.Id, cancellationToken);
        await BulkOrderItemPlanSaver.SaveAsync(_leaveStockPlanRepository, _purchasePlanRepository, result, cancellationToken);
    }
}
