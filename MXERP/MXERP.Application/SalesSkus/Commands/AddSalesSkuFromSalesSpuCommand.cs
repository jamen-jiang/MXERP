using MXERP.Domain.SalesSkus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 从销售产品批量生成销售SKU命令
/// </summary>
public class AddSalesSkuFromSalesSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public AddSalesSkuFromSalesSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    public AddSalesSkuFromSalesSpuCommand(long salesSpuId)
    {
        SalesSpuId = salesSpuId;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }
}

/// <summary>
/// 从销售产品批量生成销售SKU命令处理器
/// </summary>
[TransientService]
public sealed class AddSalesSkuFromSalesSpuCommandHandler : ICommandHandler<AddSalesSkuFromSalesSpuCommand>
{
    private readonly ISalesSkuDomainService _domainService;
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售SKU领域服务</param>
    /// <param name="repository">销售SKU仓储</param>
    public AddSalesSkuFromSalesSpuCommandHandler(ISalesSkuDomainService domainService, ISalesSkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSalesSkuFromSalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        List<SalesSku> models = await _domainService.CreateFromSalesSpuAsync(command.SalesSpuId, cancellationToken);
        foreach (SalesSku model in models)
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
