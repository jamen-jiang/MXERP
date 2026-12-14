using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.LeaveWarehouseOrders.Commands;

/// <summary>
/// 修改出仓单创建时间命令
/// </summary>
public sealed class ModifyLeaveWarehouseOrderCreationTimeCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="creationTime">创建时间(可空)</param>
    public ModifyLeaveWarehouseOrderCreationTimeCommand(long id, DateTime? creationTime)
    {
        Id = id;
        CreationTime = creationTime;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 创建时间(可空)
    /// </summary>
    public DateTime? CreationTime { get; }
}

/// <summary>
/// 修改出仓单创建时间命令处理器
/// </summary>
[TransientService]
public sealed class ModifyLeaveWarehouseOrderCreationTimeCommandHandler : ICommandHandler<ModifyLeaveWarehouseOrderCreationTimeCommand>
{
    private readonly ILeaveWarehouseOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">出仓单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public ModifyLeaveWarehouseOrderCreationTimeCommandHandler(ILeaveWarehouseOrderRepository repository, ICurrentUser currentUser)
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
    public async Task HandleAsync(ModifyLeaveWarehouseOrderCreationTimeCommand command, CancellationToken cancellationToken = default)
    {
        LeaveWarehouseOrder model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"出仓单:{command.Id}不存在!");

        model.ModifyCreateInfo(_currentUser.GetId(), _currentUser.Name ?? string.Empty, command.CreationTime);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
