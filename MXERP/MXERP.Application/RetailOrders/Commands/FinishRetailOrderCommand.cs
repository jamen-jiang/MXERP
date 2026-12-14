using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 完成散镜订单命令(对应 Java FinishRetailOrderCommand)
/// </summary>
public sealed class FinishRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    public FinishRetailOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 完成散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class FinishRetailOrderCommandHandler : ICommandHandler<FinishRetailOrderCommand>
{
    private readonly IRetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public FinishRetailOrderCommandHandler(
        IRetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository,
        ICurrentUser currentUser)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理完成散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(FinishRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderDomainService.FinishAsync(
            command.Id,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
