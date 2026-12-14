using MXERP.Domain.Companies;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 修改销售产品价格命令
/// </summary>
public sealed class ModifySalesSpuPriceCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifySalesSpuPriceCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="companyCode">公司代码</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="price">价格</param>
    public ModifySalesSpuPriceCommand(string productType, string companyCode, string code, decimal price)
    {
        ProductType = productType;
        CompanyCode = companyCode;
        Code = code;
        Price = price;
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
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }
}

/// <summary>
/// 修改销售产品价格命令处理器
/// </summary>
[TransientService]
public sealed class ModifySalesSpuPriceCommandHandler : ICommandHandler<ModifySalesSpuPriceCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    public ModifySalesSpuPriceCommandHandler(ICompanyRepository companyRepository, ISalesSpuRepository salesSpuRepository)
    {
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ModifySalesSpuPriceCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Company? company = await _companyRepository.GetByCodeAsync(command.CompanyCode, cancellationToken);
        if (company is null)
        {
            throw new UserFriendlyException($"公司{command.CompanyCode}不存在!");
        }

        SalesSpu? model = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(command.ProductType, company.Id, command.Code.Trim(), cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        model.ModifyPrice(command.Price);
        await _salesSpuRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
