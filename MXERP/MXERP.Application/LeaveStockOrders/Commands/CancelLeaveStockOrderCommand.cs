using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 取消出库单命令(对应 Java CancelLeaveStockOrderCommand)
/// </summary>
public sealed class CancelLeaveStockOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelLeaveStockOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 出库单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 取消出库单命令处理器
/// </summary>
[TransientService]
public sealed class CancelLeaveStockOrderCommandHandler : ICommandHandler<CancelLeaveStockOrderCommand>
{
    private readonly ILeaveStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelLeaveStockOrderCommandHandler(ILeaveStockOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockOrder, "command.Id")]
    public async Task HandleAsync(CancelLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        LeaveStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出库单{command.Id}不存在!");

        model.Cancel(_currentUser.GetId(), _currentUser.UserName ?? string.Empty, command.Remark);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
