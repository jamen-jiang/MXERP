using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 删除销售产品命令
/// </summary>
public sealed class RemoveSalesSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public RemoveSalesSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">销售产品Id</param>
    public RemoveSalesSpuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除销售产品命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSalesSpuCommandHandler : ICommandHandler<RemoveSalesSpuCommand>
{
    private readonly ISalesSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">销售产品仓储</param>
    public RemoveSalesSpuCommandHandler(ISalesSpuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSpu, "command.Id")]
    public async Task HandleAsync(RemoveSalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpu? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"销售产品{command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
