using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 修改批量订单运输方式与预出货时间命令(对应 Java ModifyBulkOrderDeliveryOnCommand)
/// </summary>
public sealed class ModifyBulkOrderDeliveryOnCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyBulkOrderDeliveryOnCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    public ModifyBulkOrderDeliveryOnCommand(long id, string? transportWay, DateTime? deliveryOn)
    {
        Id = id;
        TransportWay = transportWay;
        DeliveryOn = deliveryOn;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 运输方式(可空)
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }
}

/// <summary>
/// 修改批量订单运输方式与预出货时间命令处理器
/// </summary>
[TransientService]
public sealed class ModifyBulkOrderDeliveryOnCommandHandler : ICommandHandler<ModifyBulkOrderDeliveryOnCommand>
{
    private readonly IBulkOrderRepository _bulkOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    public ModifyBulkOrderDeliveryOnCommandHandler(IBulkOrderRepository bulkOrderRepository)
    {
        _bulkOrderRepository = bulkOrderRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(ModifyBulkOrderDeliveryOnCommand command, CancellationToken cancellationToken = default)
    {
        BulkOrder model = await _bulkOrderRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"批量订单:{command.Id}不存在!");

        model.Modify(command.TransportWay, command.DeliveryOn);
        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
