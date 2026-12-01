using MXERP.Domain.SalesSkus;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 新增销售SKU命令
/// </summary>
public class AddSalesSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public AddSalesSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="attributes">属性值</param>
    public AddSalesSkuCommand(string productType, long salesSpuId, string? opc, Dictionary<string, object?>? attributes)
    {
        ProductType = productType;
        SalesSpuId = salesSpuId;
        Opc = opc;
        Attributes = attributes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public Dictionary<string, object?>? Attributes { get; set; }
}

/// <summary>
/// 新增销售SKU命令处理器
/// </summary>
public sealed class AddSalesSkuCommandHandler : ICommandHandler<AddSalesSkuCommand>
{
    private readonly ISalesSkuDomainService _domainService;
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售SKU领域服务</param>
    /// <param name="repository">销售SKU仓储</param>
    public AddSalesSkuCommandHandler(ISalesSkuDomainService domainService, ISalesSkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSalesSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSku model = await _domainService.CreateAsync(
            command.ProductType,
            command.SalesSpuId,
            command.Opc,
            AttributeValueNormalizer.Normalize(command.Attributes),
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
