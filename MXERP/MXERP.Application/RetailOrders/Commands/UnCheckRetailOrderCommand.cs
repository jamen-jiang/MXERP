using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 弃审散镜订单命令(对应 Java UnCheckRetailOrderCommand)
/// </summary>
public sealed class UnCheckRetailOrderCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    /// <param name="remark">备注(可空)</param>
    public UnCheckRetailOrderCommand(long id, string? remark)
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
/// 弃审散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class UnCheckRetailOrderCommandHandler : ICommandHandler<UnCheckRetailOrderCommand>
{
    private readonly IRetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public UnCheckRetailOrderCommandHandler(
        IRetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
    }

    /// <summary>
    /// 处理弃审散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task HandleAsync(UnCheckRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrder model = await _retailOrderDomainService.UnCheckAsync(command.Id, command.Remark, cancellationToken);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
