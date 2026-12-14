using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Commands;

/// <summary>
/// 修改快递单命令
/// </summary>
public sealed class ModifyExpressOrderCommand : AddExpressOrderCommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifyExpressOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">快递单Id</param>
    /// <param name="number">快递单号</param>
    /// <param name="customerCode">客户代码</param>
    public ModifyExpressOrderCommand(long id, string number, string customerCode)
        : base(number, customerCode)
    {
        Id = id;
    }

    /// <summary>
    /// 快递单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改快递单命令处理器
/// </summary>
/// <remarks>
/// Java 侧的 modify(id, customerCode) 只改客户代码, 快递单号不参与修改; 这里保持一致。
/// </remarks>
[TransientService]
public sealed class ModifyExpressOrderCommandHandler : ICommandHandler<ModifyExpressOrderCommand, long>
{
    private readonly IExpressOrderDomainService _domainService;
    private readonly IExpressOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">快递单领域服务</param>
    /// <param name="repository">快递单仓储</param>
    public ModifyExpressOrderCommandHandler(IExpressOrderDomainService domainService, IExpressOrderRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.ExpressOrder, "command.Id")]
    public async Task<long> HandleAsync(ModifyExpressOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        ExpressOrder model = await _domainService.ModifyAsync(command.Id, command.CustomerCode, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
