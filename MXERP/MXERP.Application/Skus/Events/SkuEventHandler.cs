using MXERP.Application.Skus.Commands;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Hangfire;
using Snow.Messaging;

namespace MXERP.Application.Skus.Events;

/// <summary>
/// 产品Sku领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 SkuEventHandler 的两个 @DomainEventHandler:
/// <list type="number">
/// <item>产品保存 -> 后台异步按产品重建Sku(不阻塞当前事务);</item>
/// <item>产品删除 -> 逻辑删除该产品下的全部Sku。</item>
/// </list>
/// </remarks>
[TransientService]
public sealed class SkuEventHandler :
    IEventHandler<SpuSavedEvent>,
    IEventHandler<SpuDeletedEvent>
{
    private readonly ISkuRepository _skuRepository;
    private readonly IBackgroundJobManager _backgroundJobManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="backgroundJobManager">后台任务管理器</param>
    public SkuEventHandler(ISkuRepository skuRepository, IBackgroundJobManager backgroundJobManager)
    {
        _skuRepository = skuRepository;
        _backgroundJobManager = backgroundJobManager;
    }

    /// <summary>
    /// 产品保存后异步重建Sku
    /// </summary>
    /// <param name="event">产品保存事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>入队任务</returns>
    public Task HandleAsync(SpuSavedEvent @event, CancellationToken cancellationToken = default)
    {
        long spuId = @event.AggregateRoot.Id;

        // Java 侧用 backgroundExecutor.dispatch 异步执行, 这里改为 Hangfire 入队, 避免阻塞产品保存
        return _backgroundJobManager.EnqueueAsync<ICommandBus>(
            commandBus => commandBus.SendAsync(new AddSkuFromSpuCommand(spuId), CancellationToken.None),
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 产品删除后逻辑删除该产品下的全部Sku
    /// </summary>
    /// <param name="event">产品删除事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(SpuDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        long spuId = @event.AggregateRoot.Id;

        List<Sku> models = await _skuRepository.GetListBySpuIdAsync(spuId, cancellationToken);

        foreach (Sku model in models)
        {
            model.Delete();

            await _skuRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
