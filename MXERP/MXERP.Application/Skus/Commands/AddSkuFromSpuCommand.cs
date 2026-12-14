using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 从产品批量生成SKU命令
/// </summary>
public class AddSkuFromSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public AddSkuFromSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuId">产品Id</param>
    public AddSkuFromSpuCommand(long spuId)
    {
        SpuId = spuId;
    }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }
}

/// <summary>
/// 从产品批量生成SKU命令处理器
/// </summary>
[TransientService]
public sealed class AddSkuFromSpuCommandHandler : ICommandHandler<AddSkuFromSpuCommand>
{
    private readonly ISkuDomainService _domainService;
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">SKU领域服务</param>
    /// <param name="repository">SKU仓储</param>
    public AddSkuFromSpuCommandHandler(ISkuDomainService domainService, ISkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSkuFromSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        List<Sku> models = await _domainService.CreateFromSpuAsync(command.SpuId, cancellationToken);
        foreach (Sku model in models)
        {
            if (model.Id == 0)
            {
                await _repository.InsertAsync(model, autoSave: true, cancellationToken);
            }
            else
            {
                await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
            }
        }
    }
}
