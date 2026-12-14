using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 删除出仓单命令
/// </summary>
public sealed class RemoveLeaveWarehouseOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    public RemoveLeaveWarehouseOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 删除出仓单命令处理器
/// </summary>
[TransientService]
public sealed class RemoveLeaveWarehouseOrderCommandHandler : ICommandHandler<RemoveLeaveWarehouseOrderCommand>
{
    private readonly ILeaveWarehouseOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出仓单仓储</param>
    public RemoveLeaveWarehouseOrderCommandHandler(ILeaveWarehouseOrderRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// 处理删除出仓单命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.LeaveWarehouseOrder, "command.Id")]
    public async Task HandleAsync(RemoveLeaveWarehouseOrderCommand command, CancellationToken cancellationToken = default)
    {
        LeaveWarehouseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出仓单:{command.Id}不存在!");

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
