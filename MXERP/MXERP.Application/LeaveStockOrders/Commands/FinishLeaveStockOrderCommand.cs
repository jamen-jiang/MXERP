using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveStockOrders.Commands;

/// <summary>
/// 审核(完成)出库单命令(对应 Java FinishLeaveStockOrderCommand)
/// </summary>
public sealed class FinishLeaveStockOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库单Id</param>
    public FinishLeaveStockOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 审核(完成)出库单命令处理器
/// </summary>
[TransientService]
public sealed class FinishLeaveStockOrderCommandHandler : ICommandHandler<FinishLeaveStockOrderCommand>
{
    private readonly ILeaveStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public FinishLeaveStockOrderCommandHandler(ILeaveStockOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.LeaveStockOrder, "command.Id")]
    public async Task HandleAsync(FinishLeaveStockOrderCommand command, CancellationToken cancellationToken)
    {
        LeaveStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出库单{command.Id}不存在!");

        model.Finish(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
