using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 审核散镜订单命令(对应 Java CheckRetailOrderCommand)
/// </summary>
public sealed class CheckRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    public CheckRetailOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 审核散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class CheckRetailOrderCommandHandler : ICommandHandler<CheckRetailOrderCommand>
{
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public CheckRetailOrderCommandHandler(
        IRetailOrderRepository retailOrderRepository,
        ICurrentUser currentUser)
    {
        _retailOrderRepository = retailOrderRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理审核散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(CheckRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"散镜订单{command.Id}不存在!");
        model.Check(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
