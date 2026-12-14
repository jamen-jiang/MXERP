using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 取消申购单命令(对应 Java CancelPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class CancelPurchaseRequisitionOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelPurchaseRequisitionOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 取消申购单命令处理器
/// </summary>
[TransientService]
public sealed class CancelPurchaseRequisitionOrderCommandHandler : ICommandHandler<CancelPurchaseRequisitionOrderCommand>
{
    private readonly IPurchaseRequisitionOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">申购单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CancelPurchaseRequisitionOrderCommandHandler(IPurchaseRequisitionOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseRequisitionOrder, "command.Id")]
    public async Task HandleAsync(CancelPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseRequisitionOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"申购单:{command.Id}不存在!");

        model.Cancel(_currentUser.GetId(), _currentUser.UserName ?? string.Empty, command.Remark);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
