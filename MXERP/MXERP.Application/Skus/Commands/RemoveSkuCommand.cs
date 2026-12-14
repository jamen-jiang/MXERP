using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 删除SKU命令
/// </summary>
public sealed class RemoveSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public RemoveSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">SKU Id</param>
    public RemoveSkuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除SKU命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSkuCommandHandler : ICommandHandler<RemoveSkuCommand>
{
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">SKU仓储</param>
    public RemoveSkuCommandHandler(ISkuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Sku, "command.Id")]
    public async Task HandleAsync(RemoveSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Sku? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"Sku {command.Id}不存在!");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
