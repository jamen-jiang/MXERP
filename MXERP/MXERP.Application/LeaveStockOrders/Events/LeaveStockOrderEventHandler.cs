using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.InventoryOrders;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Events;

/// <summary>
/// 出库单领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockOrderEventHandler 的两个 @DomainEventHandler:
/// <list type="number">
/// <item>盘点单审核 -> 自动生成出库单;</item>
/// <item>红冲出库单完成 -> 把冲销数量回写到原出库单项。</item>
/// </list>
/// </remarks>
[TransientService]
public sealed class LeaveStockOrderEventHandler :
    IEventHandler<InventoryOrderCheckedEvent>,
    IEventHandler<LeaveStockOrderFinishedEvent>
{
    private readonly ILeaveStockOrderDomainService _domainService;
    private readonly ILeaveStockOrderRepository _leaveStockOrderRepository;
    private readonly IDistributedLockManager _distributedLockManager;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出库单领域服务</param>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    /// <param name="currentUser">当前用户</param>
    public LeaveStockOrderEventHandler(
        ILeaveStockOrderDomainService domainService,
        ILeaveStockOrderRepository leaveStockOrderRepository,
        IDistributedLockManager distributedLockManager,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _distributedLockManager = distributedLockManager;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 盘点单审核后生成出库单
    /// </summary>
    /// <param name="event">盘点单审核事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(InventoryOrderCheckedEvent @event, CancellationToken cancellationToken = default)
    {
        LeaveStockOrder? model = await _domainService.GenerateFromInventoryOrderAsync(
            @event.AggregateRoot.Id,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        if (model is null)
        {
            return;
        }

        await _leaveStockOrderRepository.InsertAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 红冲出库单完成后把冲销数量回写到原出库单项
    /// </summary>
    /// <param name="event">出库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(LeaveStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long leaveStockOrderId = @event.LeaveStockOrder.Id;

        LeaveStockOrder model = await _leaveStockOrderRepository.FindAsync(leaveStockOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"出库单{leaveStockOrderId}不存在!");

        // 非红冲单(没有原单)无需回写
        if (model.OriginalId is null)
        {
            return;
        }

        long originalId = model.OriginalId.Value;

        await _distributedLockManager.ExecuteAsync(
            $"{EntityConst.LeaveStockOrder}:{originalId}",
            async () =>
            {
                LeaveStockOrder original = await _leaveStockOrderRepository.FindAsync(originalId, cancellationToken)
                    ?? throw new UserFriendlyException($"原出库单{originalId}不存在!");

                foreach (LeaveStockOrderItem item in model.LeaveStockOrderItems)
                {
                    if (item.OriginalId is null)
                    {
                        throw new UserFriendlyException($"出库单项{item.Id}原出库单项Id不存在!");
                    }

                    original.UpdateReversalQty(item.OriginalId.Value, Math.Abs(item.Qty));
                }

                await _leaveStockOrderRepository.UpdateAsync(original, autoSave: true, cancellationToken);
            },
            cancellationToken: cancellationToken);
    }
}
