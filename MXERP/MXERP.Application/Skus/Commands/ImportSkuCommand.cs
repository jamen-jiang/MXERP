using MXERP.Application.Common.Commands;
using MXERP.Domain.Currencies;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.TaxRates;
using MXERP.Domain.Units;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Unit = MXERP.Domain.Units.Unit;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 导入SKU命令
/// </summary>
public sealed class ImportSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ImportSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="opc">Opc</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyCode">币种代码</param>
    /// <param name="unitCode">单位代码</param>
    /// <param name="taxRateCode">税率代码</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public ImportSkuCommand(string productType, string spuCode, string? opc, decimal? purchasePrice, string? currencyCode, string? unitCode, string? taxRateCode, decimal? moq, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
    {
        ProductType = productType;
        SpuCode = spuCode;
        Opc = opc;
        PurchasePrice = purchasePrice;
        CurrencyCode = currencyCode;
        UnitCode = unitCode;
        TaxRateCode = taxRateCode;
        Moq = moq;
        SpecAttributes = specAttributes;
        OtherAttributes = otherAttributes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    public string? UnitCode { get; set; }

    /// <summary>
    /// 税率代码
    /// </summary>
    public string? TaxRateCode { get; set; }

    /// <summary>
    /// 起订量
    /// </summary>
    public decimal? Moq { get; set; }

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
/// 导入SKU命令处理器
/// </summary>
[TransientService]
public sealed class ImportSkuCommandHandler : ICommandHandler<ImportSkuCommand>
{
    private readonly ISpuRepository _spuRepository;
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IUnitRepository _unitRepository;
    private readonly ITaxRateRepository _taxRateRepository;
    private readonly ISkuDomainService _domainService;
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    /// <param name="unitRepository">单位仓储</param>
    /// <param name="taxRateRepository">税率仓储</param>
    /// <param name="domainService">SKU领域服务</param>
    /// <param name="repository">SKU仓储</param>
    public ImportSkuCommandHandler(
        ISpuRepository spuRepository,
        ICurrencyRepository currencyRepository,
        IUnitRepository unitRepository,
        ITaxRateRepository taxRateRepository,
        ISkuDomainService domainService,
        ISkuRepository repository)
    {
        _spuRepository = spuRepository;
        _currencyRepository = currencyRepository;
        _unitRepository = unitRepository;
        _taxRateRepository = taxRateRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new System.Text.StringBuilder();

        Spu? spu = await _spuRepository.GetByProductTypeAndCodeAsync(command.ProductType, command.SpuCode, cancellationToken);
        if (spu is null)
        {
            errors.Append("产品").Append(command.SpuCode).Append("不存在,");
        }

        long? currencyId = await ResolveCurrencyIdAsync(command.CurrencyCode, errors, cancellationToken);
        long? unitId = await ResolveUnitIdAsync(command.UnitCode, errors, cancellationToken);
        long? taxRateId = await ResolveTaxRateIdAsync(command.TaxRateCode, errors, cancellationToken);

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        Sku model = await _domainService.ImportGenerateAsync(
            command.ProductType,
            spu!.Id,
            command.Opc,
            command.PurchasePrice,
            currencyId,
            unitId,
            taxRateId,
            command.Moq,
            command.SpecAttributes?.ToValueObject(),
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        if (model.Id == 0)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 解析币种Id(可空), 不存在时追加错误信息
    /// </summary>
    /// <param name="code">币种代码(可空)</param>
    /// <param name="errors">错误收集器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>币种Id(可空)</returns>
    private async Task<long?> ResolveCurrencyIdAsync(string? code, System.Text.StringBuilder errors, CancellationToken cancellationToken)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        Currency? currency = await _currencyRepository.GetByCodeAsync(code, cancellationToken);
        if (currency is null)
        {
            errors.Append("币种").Append(code).Append("不存在,");
            return null;
        }

        return currency.Id;
    }

    /// <summary>
    /// 解析单位Id(可空), 不存在时追加错误信息
    /// </summary>
    /// <param name="code">单位代码(可空)</param>
    /// <param name="errors">错误收集器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>单位Id(可空)</returns>
    private async Task<long?> ResolveUnitIdAsync(string? code, System.Text.StringBuilder errors, CancellationToken cancellationToken)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        Unit? unit = await _unitRepository.GetByCodeAsync(code, cancellationToken);
        if (unit is null)
        {
            errors.Append("单位").Append(code).Append("不存在,");
            return null;
        }

        return unit.Id;
    }

    /// <summary>
    /// 解析税率Id(可空), 不存在时追加错误信息
    /// </summary>
    /// <param name="code">税率代码(可空)</param>
    /// <param name="errors">错误收集器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>税率Id(可空)</returns>
    private async Task<long?> ResolveTaxRateIdAsync(string? code, System.Text.StringBuilder errors, CancellationToken cancellationToken)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        TaxRate? taxRate = await _taxRateRepository.GetByCodeAsync(code, cancellationToken);
        if (taxRate is null)
        {
            errors.Append("税率").Append(code).Append("不存在,");
            return null;
        }

        return taxRate.Id;
    }
}
