using MXERP.Application.Common.Commands;
using MXERP.Domain.SalesSkus;
using Snow.DependencyInjection;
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
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public AddSalesSkuCommand(string productType, long salesSpuId, string? opc, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
    {
        ProductType = productType;
        SalesSpuId = salesSpuId;
        Opc = opc;
        SpecAttributes = specAttributes;
        OtherAttributes = otherAttributes;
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
    /// 关键属性
    /// </summary>
    public SpecAttributesPayload? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性
    /// </summary>
    public Dictionary<string, object?>? OtherAttributes { get; set; }
}

/// <summary>
/// 新增销售SKU命令处理器
/// </summary>
[TransientService]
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
            command.SpecAttributes?.ToValueObject(),
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
