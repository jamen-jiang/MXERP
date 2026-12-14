using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 取消入库单命令(对应 Java CancelEnterStockOrderCommand)
/// </summary>
public sealed class CancelEnterStockOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">入库单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelEnterStockOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 入库单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 取消入库单命令处理器
/// </summary>
[TransientService]
public sealed class CancelEnterStockOrderCommandHandler : ICommandHandler<CancelEnterStockOrderCommand>
{
    private readonly IEnterStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">入库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelEnterStockOrderCommandHandler(IEnterStockOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EnterStockOrder, "command.Id")]
    public async Task HandleAsync(CancelEnterStockOrderCommand command, CancellationToken cancellationToken)
    {
        EnterStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"入库单{command.Id}不存在!");

        model.Cancel(_currentUser.GetId(), _currentUser.UserName ?? string.Empty, command.Remark);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
