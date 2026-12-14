using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 同步散镜订单跟踪到 HKO Tracking 命令(对应 Java SyncToHkoTrackingRetailOrderTrackingCommand)
/// </summary>
public sealed class SyncToHkoTrackingRetailOrderTrackingCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单跟踪Id</param>
    /// <param name="retailOrderId">散镜订单Id</param>
    public SyncToHkoTrackingRetailOrderTrackingCommand(long id, long retailOrderId)
    {
        Id = id;
        RetailOrderId = retailOrderId;
    }

    /// <summary>
    /// 散镜订单跟踪Id
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long RetailOrderId { get; }
}

/// <summary>
/// 同步散镜订单跟踪到 HKO Tracking 命令处理器
/// </summary>
[TransientService]
public sealed class SyncToHkoTrackingRetailOrderTrackingCommandHandler : ICommandHandler<SyncToHkoTrackingRetailOrderTrackingCommand>
{
    private readonly IRetailOrderRepository _retailOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public SyncToHkoTrackingRetailOrderTrackingCommandHandler(IRetailOrderRepository retailOrderRepository)
    {
        _retailOrderRepository = retailOrderRepository;
    }

    /// <summary>
    /// 处理同步散镜订单跟踪到 HKO Tracking 命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.RetailOrderId")]
    public async Task HandleAsync(SyncToHkoTrackingRetailOrderTrackingCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder? model = await _retailOrderRepository.GetWithDetailsAsync(command.RetailOrderId, cancellationToken);
        if (model is null)
        {
            return;
        }

        model.SyncHkoTracking(command.Id);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
