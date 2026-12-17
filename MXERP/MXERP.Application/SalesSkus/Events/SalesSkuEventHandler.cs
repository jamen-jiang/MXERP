using MXERP.Application.SalesSkus.Commands;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Events;

/// <summary>
/// 销售SKU事件处理器: 销售产品保存后批量生成销售SKU, 删除后清理其下销售SKU
/// </summary>
/// <remarks>
/// 对应 Java 侧 SalesSkuEventHandler。Java 用 backgroundExecutor 异步派发,
/// C# 侧事件处理本身在写库之后执行, 这里直接同步发送命令(命令总线内部即为独立事务边界)。
/// </remarks>
[TransientService]
public sealed class SalesSkuEventHandler :
    IEventHandler<SalesSpuSavedEvent>,
    IEventHandler<SalesSpuDeletedEvent>
{
    private readonly ICommandBus _commandBus;
    private readonly ISalesSkuRepository _salesSkuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    public SalesSkuEventHandler(ICommandBus commandBus, ISalesSkuRepository salesSkuRepository)
    {
        _commandBus = commandBus;
        _salesSkuRepository = salesSkuRepository;
    }

    /// <inheritdoc />
    public Task HandleAsync(SalesSpuSavedEvent @event, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(@event);

        // await _commandBus.SendAsync(new AddSalesSkuFromSalesSpuCommand(@event.AggregateRoot.Id), cancellationToken);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task HandleAsync(SalesSpuDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(@event);

        List<SalesSku> list = await _salesSkuRepository.GetBySalesSpuIdAsync(@event.AggregateRoot.Id, cancellationToken);
        foreach (SalesSku item in list)
        {
            item.Delete();
            await _salesSkuRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }
    }
}
