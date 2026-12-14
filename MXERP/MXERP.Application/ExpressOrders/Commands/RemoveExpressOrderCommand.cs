using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Commands;

/// <summary>
/// 删除快递单命令
/// </summary>
public sealed class RemoveExpressOrderCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public RemoveExpressOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">快递单Id</param>
    public RemoveExpressOrderCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 快递单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除快递单命令处理器
/// </summary>
[TransientService]
public sealed class RemoveExpressOrderCommandHandler : ICommandHandler<RemoveExpressOrderCommand>
{
    private readonly IExpressOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">快递单仓储</param>
    public RemoveExpressOrderCommandHandler(IExpressOrderRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.ExpressOrder, "command.Id")]
    public async Task HandleAsync(RemoveExpressOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        ExpressOrder? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"快递单{command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
