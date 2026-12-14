using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.BulkOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.BulkOrders.Commands;

/// <summary>
/// 完成批量订单命令(对应 Java FinishBulkOrderCommand)
/// </summary>
public sealed class FinishBulkOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public FinishBulkOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public FinishBulkOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 完成批量订单命令处理器
/// </summary>
[TransientService]
public sealed class FinishBulkOrderCommandHandler : ICommandHandler<FinishBulkOrderCommand>
{
    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public FinishBulkOrderCommandHandler(IBulkOrderRepository bulkOrderRepository, ICurrentUser currentUser)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.BulkOrder, "command.Id")]
    public async Task HandleAsync(FinishBulkOrderCommand command, CancellationToken cancellationToken = default)
    {
        BulkOrder model = await _bulkOrderRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"批量订单:{command.Id}不存在!");

        model.Finish(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);
        await _bulkOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
