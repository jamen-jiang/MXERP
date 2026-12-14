using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Users;

namespace MXERP.Application.EnterStockOrders.Events;

/// <summary>
/// 入库单领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 EnterStockOrderEventHandler 的两个 @DomainEventHandler:
/// <list type="number">
/// <item>盘点单审核 -> 自动生成入库单;</item>
/// <item>红冲入库单完成 -> 把冲销数量回写到原入库单项。</item>
/// </list>
/// </remarks>
[TransientService]
public sealed class EnterStockOrderEventHandler :
    IEventHandler<InventoryOrderCheckedEvent>,
    IEventHandler<EnterStockOrderFinishedEvent>
{
    private readonly IEnterStockOrderDomainService _domainService;
    private readonly IEnterStockOrderRepository _enterStockOrderRepository;
    private readonly IDistributedLockManager _distributedLockManager;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">入库单领域服务</param>
    /// <param name="enterStockOrderRepository">入库单仓储</param>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    /// <param name="currentUser">当前用户</param>
    public EnterStockOrderEventHandler(
        IEnterStockOrderDomainService domainService,
        IEnterStockOrderRepository enterStockOrderRepository,
        IDistributedLockManager distributedLockManager,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _enterStockOrderRepository = enterStockOrderRepository;
        _distributedLockManager = distributedLockManager;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 盘点单审核后生成入库单
    /// </summary>
    /// <param name="event">盘点单审核事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(InventoryOrderCheckedEvent @event, CancellationToken cancellationToken = default)
    {
        EnterStockOrder? model = await _domainService.GenerateFromInventoryOrderAsync(
            @event.AggregateRoot.Id,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        if (model is null)
        {
            return;
        }

        await _enterStockOrderRepository.InsertAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 红冲入库单完成后把冲销数量回写到原入库单项
    /// </summary>
    /// <param name="event">入库单完成事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(EnterStockOrderFinishedEvent @event, CancellationToken cancellationToken = default)
    {
        long enterStockOrderId = @event.EnterStockOrder.Id;

        EnterStockOrder model = await _enterStockOrderRepository.GetByIdAsync(enterStockOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"入库单{enterStockOrderId}不存在!");

        // 非红冲单(没有原单)无需回写
        if (model.OriginalId is null)
        {
            return;
        }

        long originalId = model.OriginalId.Value;

        await _distributedLockManager.ExecuteAsync(
            $"{EntityConst.EnterStockOrder}:{originalId}",
            async () =>
            {
                // 领域服务内部逐项校验原入库单项Id并累加冲销数量, 返回待保存的原入库单
                EnterStockOrder? original = await _domainService.UpdateReversalQtyAsync(enterStockOrderId, cancellationToken);

                if (original is null)
                {
                    return;
                }

                await _enterStockOrderRepository.UpdateAsync(original, autoSave: true, cancellationToken);
            },
            cancellationToken: cancellationToken);
    }
}
