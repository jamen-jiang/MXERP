using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 审核采购单命令: 对应 Java 侧 CheckPurchaseOrderCommand
/// </summary>
public sealed class CheckPurchaseOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    public CheckPurchaseOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 审核采购单命令处理器
/// </summary>
[TransientService]
public sealed class CheckPurchaseOrderCommandHandler : ICommandHandler<CheckPurchaseOrderCommand>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">采购单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public CheckPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PurchaseOrder, "command.Id")]
    public async Task HandleAsync(CheckPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        PurchaseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"采购单:{command.Id}不存在!");

        model.Check(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
