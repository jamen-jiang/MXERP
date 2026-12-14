using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 审核(完成)入库单命令(对应 Java FinishEnterStockOrderCommand)
/// </summary>
public sealed class FinishEnterStockOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">入库单Id</param>
    public FinishEnterStockOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 入库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 审核(完成)入库单命令处理器
/// </summary>
[TransientService]
public sealed class FinishEnterStockOrderCommandHandler : ICommandHandler<FinishEnterStockOrderCommand>
{
    private readonly IEnterStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">入库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public FinishEnterStockOrderCommandHandler(IEnterStockOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EnterStockOrder, "command.Id")]
    public async Task HandleAsync(FinishEnterStockOrderCommand command, CancellationToken cancellationToken)
    {
        EnterStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"入库单{command.Id}不存在!");

        model.Finish(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
