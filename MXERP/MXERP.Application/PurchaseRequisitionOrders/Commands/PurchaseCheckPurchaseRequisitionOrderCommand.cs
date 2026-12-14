using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 申购单采购审核命令(对应 Java PurchaseCheckPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class PurchaseCheckPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public PurchaseCheckPurchaseRequisitionOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 申购单采购审核命令处理器
/// </summary>
[TransientService]
public sealed class PurchaseCheckPurchaseRequisitionOrderCommandHandler : ICommandHandler<PurchaseCheckPurchaseRequisitionOrderCommand>
{
    private readonly IPurchaseRequisitionOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">申购单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public PurchaseCheckPurchaseRequisitionOrderCommandHandler(IPurchaseRequisitionOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseRequisitionOrder, "command.Id")]
    public async Task HandleAsync(PurchaseCheckPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseRequisitionOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"申购单:{command.Id}不存在!");

        model.Check(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
