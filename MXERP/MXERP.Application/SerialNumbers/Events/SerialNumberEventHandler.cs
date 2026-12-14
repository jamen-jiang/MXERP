using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;

namespace MXERP.Application.SerialNumbers.Events;

/// <summary>
/// 流水号领域事件处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 SerialNumberEventHandler 的 @DomainEventHandler:
/// 单据新增时校验流水号类型是否已配置。
/// Java 侧的 increment() 已被注释, 这里同样只做校验与保存, 不改动流水号。
/// </remarks>
[TransientService]
public sealed class SerialNumberEventHandler : IEventHandler<OrderAddedEvent>
{
    private readonly ISerialNumberRepository _serialNumberRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberRepository">流水号仓储</param>
    public SerialNumberEventHandler(ISerialNumberRepository serialNumberRepository)
    {
        _serialNumberRepository = serialNumberRepository;
    }

    /// <summary>
    /// 单据新增时校验流水号配置
    /// </summary>
    /// <param name="event">单据新增事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task HandleAsync(OrderAddedEvent @event, CancellationToken cancellationToken = default)
    {
        SerialNumber model = await _serialNumberRepository.GetByTypeAsync(@event.Type, cancellationToken)
            ?? throw new UserFriendlyException($"流水号类型 {@event.Type} 未配置!");

        await _serialNumberRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
