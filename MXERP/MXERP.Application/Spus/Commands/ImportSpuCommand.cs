using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.Currencies;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuBrands;
using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;
using Snow.DependencyInjection;
using Snow.Messaging;
using MXERP.Domain.Units;
using Snow.Exceptions;
using UnitEntity = MXERP.Domain.Units.Unit;

namespace MXERP.Application.Spus.Commands;

/// <summary>
/// 导入产品命令
/// </summary>
public sealed class ImportSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="group">组别</param>
    /// <param name="supplierCode">供应商代码</param>
    /// <param name="brandCode">品牌代码</param>
    /// <param name="code">产品代码</param>
    /// <param name="name">产品名称</param>
    /// <param name="description">产品描述</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyCode">币种代码</param>
    /// <param name="unitCode">单位代码</param>
    /// <param name="taxRateCode">税率代码</param>
    /// <param name="moq">起订量</param>
    /// <param name="remark">备注</param>
    /// <param name="attributes">属性值</param>
    /// <param name="companyCodes">公司代码集合</param>
    public ImportSpuCommand(
        string productType,
        string? group,
        string supplierCode,
        string? brandCode,
        string code,
        string name,
        string? description,
        decimal purchasePrice,
        string currencyCode,
        string unitCode,
        string? taxRateCode,
        decimal? moq,
        string? remark,
        SortedDictionary<string, object?>? attributes,
        List<string>? companyCodes)
    {
        ProductType = productType;
        Group = group;
        SupplierCode = supplierCode;
        BrandCode = brandCode;
        Code = code;
        Name = name;
        Description = description;
        PurchasePrice = purchasePrice;
        CurrencyCode = currencyCode;
        UnitCode = unitCode;
        TaxRateCode = taxRateCode;
        Moq = moq;
        Remark = remark;
        Attributes = attributes;
        CompanyCodes = companyCodes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 组别
    /// </summary>
    public string? Group { get; private set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; private set; } = string.Empty;

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string? BrandCode { get; private set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal PurchasePrice { get; private set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyCode { get; private set; } = string.Empty;

    /// <summary>
    /// 单位代码
    /// </summary>
    public string UnitCode { get; private set; } = string.Empty;

    /// <summary>
    /// 税率代码
    /// </summary>
    public string? TaxRateCode { get; private set; }

    /// <summary>
    /// 起订量
    /// </summary>
    public decimal? Moq { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; private set; }

    /// <summary>
    /// 公司代码集合
    /// </summary>
    public List<string>? CompanyCodes { get; private set; }
}

/// <summary>
/// 导入产品命令处理器
/// </summary>
[TransientService]
public sealed class ImportSpuCommandHandler : ICommandHandler<ImportSpuCommand>
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ISpuBrandRepository _spuBrandRepository;
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IUnitRepository _unitRepository;
    private readonly ITaxRateRepository _taxRateRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly SpuDomainService _domainService;
    private readonly ISpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="spuBrandRepository">产品品牌仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    /// <param name="unitRepository">单位仓储</param>
    /// <param name="taxRateRepository">税率仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="domainService">产品领域服务</param>
    /// <param name="repository">产品仓储</param>
    public ImportSpuCommandHandler(
        ISupplierRepository supplierRepository,
        ISpuBrandRepository spuBrandRepository,
        ICurrencyRepository currencyRepository,
        IUnitRepository unitRepository,
        ITaxRateRepository taxRateRepository,
        ICompanyRepository companyRepository,
        SpuDomainService domainService,
        ISpuRepository repository)
    {
        _supplierRepository = supplierRepository;
        _spuBrandRepository = spuBrandRepository;
        _currencyRepository = currencyRepository;
        _unitRepository = unitRepository;
        _taxRateRepository = taxRateRepository;
        _companyRepository = companyRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new System.Text.StringBuilder();

        Supplier? supplier = await _supplierRepository.GetByCodeAsync(command.SupplierCode, cancellationToken);
        if (supplier is null)
        {
            errors.Append("供应商").Append(command.SupplierCode).Append("不存在,");
        }

        SpuBrand? brand = null;
        if (!command.BrandCode.IsNullOrWhiteSpace())
        {
            brand = await _spuBrandRepository.GetByCodeAsync(command.BrandCode!, cancellationToken);
            if (brand is null)
            {
                errors.Append("产品品牌").Append(command.BrandCode).Append("不存在,");
            }
        }

        Currency? currency = await _currencyRepository.GetByCodeAsync(command.CurrencyCode, cancellationToken);
        if (currency is null)
        {
            errors.Append("币种").Append(command.CurrencyCode).Append("不存在,");
        }

        UnitEntity? unit = await _unitRepository.GetByCodeAsync(command.UnitCode, cancellationToken);
        if (unit is null)
        {
            errors.Append("单位").Append(command.UnitCode).Append("不存在,");
        }

        TaxRate? taxRate = null;
        if (!command.TaxRateCode.IsNullOrWhiteSpace())
        {
            taxRate = await _taxRateRepository.GetByCodeAsync(command.TaxRateCode!, cancellationToken);
            if (taxRate is null)
            {
                errors.Append("税率").Append(command.TaxRateCode).Append("不存在,");
            }
        }

        List<long>? companyIds = null;
        if (command.CompanyCodes is { Count: > 0 })
        {
            companyIds = [];
            foreach (string companyCode in command.CompanyCodes)
            {
                Company? company = await _companyRepository.GetByCodeAsync(companyCode, cancellationToken);
                if (company is null)
                {
                    errors.Append("公司").Append(companyCode).Append("不存在,");
                }
                else
                {
                    companyIds.Add(company.Id);
                }
            }
        }

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        Spu model = await _domainService.ImportCreateAsync(
            command.ProductType,
            command.Group,
            supplier!.Id,
            brand?.Id,
            command.Code,
            command.Name,
            command.Description,
            command.PurchasePrice,
            currency!.Id,
            unit!.Id,
            taxRate?.Id,
            command.Moq,
            command.Remark,
            command.Attributes,
            companyIds,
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
}
