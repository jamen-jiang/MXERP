using MXERP.Domain.OrderEvents;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.OrderEvents.Commands;

/// <summary>
/// 删除订单事件命令: 对应 Java 侧 RemoveOrderEventCommand(批量 Id)
/// </summary>
public sealed class RemoveOrderEventCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">订单事件Id列表</param>
    public RemoveOrderEventCommand(IReadOnlyCollection<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 订单事件Id列表
    /// </summary>
    public IReadOnlyCollection<long> Ids { get; private set; }
}

/// <summary>
/// 删除订单事件处理器: 对应 Java 侧 RemoveOrderEventCommandHandler
/// <para>Java 逐个 get, 找不到就跳过; 找到则 delete() 后 save。C# 侧实体 Delete() 置 IsDeleted=true, 再 UpdateAsync 落库(软删)。</para>
/// </summary>
[TransientService]
public sealed class RemoveOrderEventCommandHandler : ICommandHandler<RemoveOrderEventCommand>
{
    private readonly IOrderEventRepository _orderEventRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="orderEventRepository">订单事件仓储</param>
    public RemoveOrderEventCommandHandler(IOrderEventRepository orderEventRepository)
    {
        _orderEventRepository = orderEventRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(RemoveOrderEventCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        foreach (long id in command.Ids)
        {
            OrderEvent? model = await _orderEventRepository.FindAsync(id, cancellationToken: cancellationToken);
            if (model is null)
            {
                continue;
            }

            model.Delete();
            await _orderEventRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
