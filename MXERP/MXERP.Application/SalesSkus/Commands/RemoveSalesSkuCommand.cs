using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSkus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 删除销售SKU命令
/// </summary>
public sealed class RemoveSalesSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public RemoveSalesSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    public RemoveSalesSkuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 删除销售SKU命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSalesSkuCommandHandler : ICommandHandler<RemoveSalesSkuCommand>
{
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">销售SKU仓储</param>
    public RemoveSalesSkuCommandHandler(ISalesSkuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSku, "command.Id")]
    public async Task HandleAsync(RemoveSalesSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSku? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"销售Sku {command.Id}不存在");
        }

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
