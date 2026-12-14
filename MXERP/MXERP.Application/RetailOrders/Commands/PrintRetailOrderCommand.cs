using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 打印散镜订单命令(对应 Java PrintRetailOrderCommand)
/// </summary>
public sealed class PrintRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    public PrintRetailOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 打印散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class PrintRetailOrderCommandHandler : ICommandHandler<PrintRetailOrderCommand>
{
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public PrintRetailOrderCommandHandler(
        IRetailOrderRepository retailOrderRepository,
        ICurrentUser currentUser)
    {
        _retailOrderRepository = retailOrderRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理打印散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(PrintRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"散镜订单{command.Id}不存在!");
        model.Print(_currentUser.GetId(), _currentUser.UserName ?? string.Empty);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
