using MXERP.Application.Emails.Commands;
using MXERP.Domain.BulkOrders;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Messaging;

namespace MXERP.Application.Emails.Events;

/// <summary>
/// 邮件事件处理器(对应 Java 的 EmailEventHandler)
/// </summary>
/// <remarks>
/// 批量订单创建后发通知邮件。邮件属于附带通知, 任何异常都吞掉, 不能影响下单本身。
/// </remarks>
[TransientService]
public sealed class EmailEventHandler : IEventHandler<BulkOrderAddedEvent>
{
    private readonly ICommandBus _commandBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    public EmailEventHandler(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }

    /// <inheritdoc />
    public async Task HandleAsync(BulkOrderAddedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            await _commandBus.SendAsync(new SendEmailCommand(@event.BulkOrder.Id), cancellationToken);
        }
        catch (Exception)
        {
            // 通知邮件失败不影响批量订单创建
        }
    }
}
