using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 提交申购单命令(对应 Java CommitPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class CommitPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public CommitPurchaseRequisitionOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 提交申购单命令处理器
/// </summary>
[TransientService]
public sealed class CommitPurchaseRequisitionOrderCommandHandler : ICommandHandler<CommitPurchaseRequisitionOrderCommand>
{
    private readonly IPurchaseRequisitionOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">申购单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CommitPurchaseRequisitionOrderCommandHandler(IPurchaseRequisitionOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseRequisitionOrder, "command.Id")]
    public async Task HandleAsync(CommitPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseRequisitionOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"申购单:{command.Id}不存在!");

        model.Commit(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
