using MXERP.Application.Common.Commands;
using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 新增SKU命令
/// </summary>
public class AddSkuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public AddSkuCommand(string productType, long spuId, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
    {
        ProductType = productType;
        SpuId = spuId;
        Opc = opc;
        PurchasePrice = purchasePrice;
        CurrencyId = currencyId;
        UnitId = unitId;
        TaxRateId = taxRateId;
        Moq = moq;
        SpecAttributes = specAttributes;
        OtherAttributes = otherAttributes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; private set; }

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; private set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal? PurchasePrice { get; private set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long? CurrencyId { get; private set; }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long? UnitId { get; private set; }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long? TaxRateId { get; private set; }

    /// <summary>
    /// 起订量
    /// </summary>
    public decimal? Moq { get; private set; }

    /// <summary>
    /// 关键属性
    /// </summary>
    public SpecAttributesPayload? SpecAttributes { get; private set; }

    /// <summary>
    /// 非关键属性
    /// </summary>
    public Dictionary<string, object?>? OtherAttributes { get; private set; }
}

/// <summary>
/// 新增SKU命令处理器
/// </summary>
[TransientService]
public sealed class AddSkuCommandHandler : ICommandHandler<AddSkuCommand>
{
    private readonly SkuDomainService _domainService;
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">SKU领域服务</param>
    /// <param name="repository">SKU仓储</param>
    public AddSkuCommandHandler(SkuDomainService domainService, ISkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Sku model = await _domainService.CreateAsync(
            command.ProductType,
            command.SpuId,
            command.Opc,
            command.PurchasePrice,
            command.CurrencyId,
            command.UnitId,
            command.TaxRateId,
            command.Moq,
            command.SpecAttributes?.ToValueObject(),
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
