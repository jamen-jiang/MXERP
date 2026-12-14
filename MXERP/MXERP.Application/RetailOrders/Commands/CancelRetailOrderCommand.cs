using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 取消散镜订单命令(对应 Java CancelRetailOrderCommand)
/// </summary>
public sealed class CancelRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    /// <param name="remark">备注(可空)</param>
    public CancelRetailOrderCommand(long id, string? remark)
    {
        Id = id;
        Remark = remark;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; }
}

/// <summary>
/// 取消散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class CancelRetailOrderCommandHandler : ICommandHandler<CancelRetailOrderCommand>
{
    private readonly IRetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public CancelRetailOrderCommandHandler(
        IRetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository,
        ICurrentUser currentUser)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理取消散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(CancelRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderDomainService.CancelAsync(
            command.Id,
            command.Remark,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
