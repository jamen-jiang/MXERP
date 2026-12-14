using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 停订SKU命令
/// </summary>
public sealed class DisableSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public DisableSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">SKU Id</param>
    public DisableSkuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 停订SKU命令处理器
/// </summary>
[TransientService]
public sealed class DisableSkuCommandHandler : ICommandHandler<DisableSkuCommand>
{
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">SKU仓储</param>
    public DisableSkuCommandHandler(ISkuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Sku, "command.Id")]
    public async Task HandleAsync(DisableSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Sku? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"Sku {command.Id}不存在!");
        }

        model.Disable();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
