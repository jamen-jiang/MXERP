using MXERP.Application.Common.Commands;
using MXERP.Domain.Companies;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 导入销售SKU命令
/// </summary>
public sealed class ImportSalesSkuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ImportSalesSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="companyCode">公司代码</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public ImportSalesSkuCommand(string productType, string companyCode, string salesSpuCode, string? opc, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
    {
        ProductType = productType;
        CompanyCode = companyCode;
        SalesSpuCode = salesSpuCode;
        Opc = opc;
        SpecAttributes = specAttributes;
        OtherAttributes = otherAttributes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; set; } = string.Empty;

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
/// 导入销售SKU命令处理器
/// </summary>
[TransientService]
public sealed class ImportSalesSkuCommandHandler : ICommandHandler<ImportSalesSkuCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ISalesSkuDomainService _domainService;
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="domainService">销售SKU领域服务</param>
    /// <param name="repository">销售SKU仓储</param>
    public ImportSalesSkuCommandHandler(
        ICompanyRepository companyRepository,
        ISalesSpuRepository salesSpuRepository,
        ISalesSkuDomainService domainService,
        ISalesSkuRepository repository)
    {
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSalesSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new System.Text.StringBuilder();

        Company? company = await _companyRepository.GetByCodeAsync(command.CompanyCode, cancellationToken);
        SalesSpu? salesSpu = null;
        if (company is null)
        {
            errors.Append("公司").Append(command.CompanyCode).Append("不存在,");
        }
        else
        {
            salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(
                command.ProductType,
                company.Id,
                command.SalesSpuCode,
                cancellationToken);

            if (salesSpu is null)
            {
                errors.Append("公司").Append(command.CompanyCode)
                    .Append("销售产品").Append(command.SalesSpuCode).Append("不存在,");
            }
        }

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        SalesSku model = await _domainService.ImportGenerateAsync(
            command.ProductType,
            salesSpu!.Id,
            command.Opc,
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
}
