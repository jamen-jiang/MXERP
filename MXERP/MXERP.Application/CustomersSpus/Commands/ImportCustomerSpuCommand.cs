using Snow.DependencyInjection;
using System.Text;
using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Commands;

/// <summary>
/// 导入客人产品命令(对应 Java ImportCustomerSpuCommand)
/// <para>Excel 里给的是公司代码 / 销售产品代码 / 品牌代码, 先在这里翻译成 Id 再交给领域服务。</para>
/// </summary>
public sealed class ImportCustomerSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="bagNumber">镜袋编号(可空)</param>
    /// <param name="companyCode">公司代码</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="brandCode">品牌代码</param>
    public ImportCustomerSpuCommand(string productType, string code, string name, string? bagNumber, string companyCode, string salesSpuCode, string brandCode)
    {
        ProductType = productType;
        Code = code;
        Name = name;
        BagNumber = bagNumber;
        CompanyCode = companyCode;
        SalesSpuCode = salesSpuCode;
        BrandCode = brandCode;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 镜袋编号(可空)
    /// </summary>
    public string? BagNumber { get; private set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; private set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; private set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string BrandCode { get; private set; }
}

/// <summary>
/// 导入客人产品处理器(对应 Java ImportCustomerSpuCommandHandler)
/// <para>公司 / 销售产品 / 品牌任一找不到就把错误拼成一句话抛出去, 与 Java 侧 StringUtils.strip(errors, ",") 一致。</para>
/// </summary>
[TransientService]
public sealed class ImportCustomerSpuCommandHandler : ICommandHandler<ImportCustomerSpuCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly CustomerSpuDomainService _domainService;
    private readonly ICustomerSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="domainService">客人产品领域服务</param>
    /// <param name="repository">客人产品仓储</param>
    public ImportCustomerSpuCommandHandler(
        ICompanyRepository companyRepository,
        ISalesSpuRepository salesSpuRepository,
        IBrandRepository brandRepository,
        CustomerSpuDomainService domainService,
        ICustomerSpuRepository repository)
    {
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _brandRepository = brandRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportCustomerSpuCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new StringBuilder();

        Company? company = await _companyRepository.GetByCodeAsync(command.CompanyCode ?? string.Empty, cancellationToken);
        SalesSpu? salesSpu = null;
        if (company is null)
        {
            _ = errors.Append("公司" + command.CompanyCode + "不存在,");
        }
        else
        {
            salesSpu = await _salesSpuRepository.GetByProductTypeAndCustomerGroupIdAndCodeAsync(
                command.ProductType,
                company.Id,
                command.SalesSpuCode ?? string.Empty,
                cancellationToken
            );

            if (salesSpu is null)
            {
                _ = errors.Append("公司" + command.CompanyCode + "销售产品代码" + command.SalesSpuCode + "不存在,");
            }
        }

        Brand? brand = await _brandRepository.GetByCodeAsync(command.BrandCode ?? string.Empty, cancellationToken);
        if (brand is null)
        {
            _ = errors.Append("品牌代码" + command.BrandCode + "不存在,");
        }

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        CustomerSpu model = await _domainService.ImportGenerateAsync(
            command.ProductType,
            command.Code,
            command.Name,
            command.BagNumber,
            salesSpu!.Id,
            brand!.Id,
            cancellationToken
        );

        if (model.Id == 0)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
