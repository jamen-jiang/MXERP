using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 删除出仓单项命令
/// </summary>
public sealed class RemoveLeaveWarehouseOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveWarehouseOrderId">出仓单Id</param>
    /// <param name="id">出仓单项Id</param>
    public RemoveLeaveWarehouseOrderItemCommand(long leaveWarehouseOrderId, long id)
    {
        LeaveWarehouseOrderId = leaveWarehouseOrderId;
        Id = id;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long LeaveWarehouseOrderId { get; }

    /// <summary>
    /// 出仓单项Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 删除出仓单项命令处理器
/// </summary>
[TransientService]
public sealed class RemoveLeaveWarehouseOrderItemCommandHandler : ICommandHandler<RemoveLeaveWarehouseOrderItemCommand>
{
    private readonly ILeaveWarehouseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出仓单仓储</param>
    public RemoveLeaveWarehouseOrderItemCommandHandler(ILeaveWarehouseOrderRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// 处理删除出仓单项命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.LeaveWarehouseOrder, "command.LeaveWarehouseOrderId")]
    public async Task HandleAsync(RemoveLeaveWarehouseOrderItemCommand command, CancellationToken cancellationToken = default)
    {
        LeaveWarehouseOrder model = await _repository.FindAsync(command.LeaveWarehouseOrderId, cancellationToken)
            ?? throw new UserFriendlyException($"出仓单:{command.LeaveWarehouseOrderId}不存在!");

        model.DeleteItem(command.Id);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
