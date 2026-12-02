using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Security.Users;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 修改出仓单创建时间命令
/// </summary>
public sealed class ModifyLeaveWarehouseOrderCreatedOnCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="createdOn">创建时间(可空)</param>
    public ModifyLeaveWarehouseOrderCreatedOnCommand(long id, DateTime? createdOn)
    {
        Id = id;
        CreatedOn = createdOn;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 创建时间(可空)
    /// </summary>
    public DateTime? CreatedOn { get; }
}

/// <summary>
/// 修改出仓单创建时间命令处理器
/// </summary>
public sealed class ModifyLeaveWarehouseOrderCreatedOnCommandHandler : ICommandHandler<ModifyLeaveWarehouseOrderCreatedOnCommand>
{
    private readonly ILeaveWarehouseOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出仓单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public ModifyLeaveWarehouseOrderCreatedOnCommandHandler(ILeaveWarehouseOrderRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理修改出仓单创建时间命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [DistributedLock(EntityConst.LeaveWarehouseOrder, "command.Id")]
    public async Task HandleAsync(ModifyLeaveWarehouseOrderCreatedOnCommand command, CancellationToken cancellationToken = default)
    {
        LeaveWarehouseOrder model = await _repository.FindAsync(command.Id, true, cancellationToken)
            ?? throw new UserFriendlyException($"出仓单:{command.Id}不存在!");

        model.ModifyCreateInfo(_currentUser.GetId(), _currentUser.Name ?? string.Empty, command.CreatedOn);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
