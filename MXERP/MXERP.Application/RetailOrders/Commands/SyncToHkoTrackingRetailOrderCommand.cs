using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 同步散镜订单到 HKO Tracking 命令(对应 Java SyncToHkoTrackingRetailOrderCommand)
/// </summary>
public sealed class SyncToHkoTrackingRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    public SyncToHkoTrackingRetailOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 同步散镜订单到 HKO Tracking 命令处理器
/// </summary>
[TransientService]
public sealed class SyncToHkoTrackingRetailOrderCommandHandler : ICommandHandler<SyncToHkoTrackingRetailOrderCommand>
{
    private readonly IRetailOrderRepository _retailOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public SyncToHkoTrackingRetailOrderCommandHandler(IRetailOrderRepository retailOrderRepository)
    {
        _retailOrderRepository = retailOrderRepository;
    }

    /// <summary>
    /// 处理同步散镜订单到 HKO Tracking 命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(SyncToHkoTrackingRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"散镜订单{command.Id}不存在!");
        model.SyncHkoTracking();
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
