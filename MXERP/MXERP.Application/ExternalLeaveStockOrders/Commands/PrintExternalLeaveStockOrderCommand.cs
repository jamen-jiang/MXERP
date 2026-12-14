using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.ExternalLeaveStockOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.ExternalLeaveStockOrders.Commands;

/// <summary>
/// 打印外部出库单命令(对应 Java PrintExternalLeaveStockOrderCommand)
/// </summary>
public sealed class PrintExternalLeaveStockOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">外部出库单Id</param>
    public PrintExternalLeaveStockOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 外部出库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 打印外部出库单命令处理器
/// </summary>
[TransientService]
public sealed class PrintExternalLeaveStockOrderCommandHandler : ICommandHandler<PrintExternalLeaveStockOrderCommand>
{
    private readonly IExternalLeaveStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">外部出库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public PrintExternalLeaveStockOrderCommandHandler(IExternalLeaveStockOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.ExternalLeaveStockOrder, "command.Id")]
    public async Task HandleAsync(PrintExternalLeaveStockOrderCommand command, CancellationToken cancellationToken = default)
    {
        ExternalLeaveStockOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"外部出库单:{command.Id}不存在!");

        model.Print(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
