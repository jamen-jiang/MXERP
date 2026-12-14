using MXERP.Domain.Companies;
using MXERP.Domain.Currencies;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Companies.Commands;

/// <summary>
/// 导入公司命令: 不存在则新建, 存在则修改(对应 Java 的 ImportCompanyCommand)
/// </summary>
/// <remarks>
/// 币种用代码而非Id: Excel 里填的是币种代码, 由处理器换成Id。
/// </remarks>
public sealed class ImportCompanyCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="region">区域</param>
    /// <param name="group">组别(可空)</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="shortName">简称(可空)</param>
    /// <param name="numberCode">数字代码(可空)</param>
    /// <param name="telephone">电话号码(可空)</param>
    /// <param name="fax">传真(可空)</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="areaCode">地区代码(可空)</param>
    /// <param name="postCode">邮政编码(可空)</param>
    /// <param name="currencyCode">币种代码</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="billingAddress">账户地址(可空)</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public ImportCompanyCommand(
        string region,
        string? group,
        string code,
        string name,
        string? shortName,
        string? numberCode,
        string? telephone,
        string? fax,
        string? email,
        string? areaCode,
        string? postCode,
        string currencyCode,
        string? address,
        string? billingAddress,
        int? sort,
        string? remark)
    {
        Region = region;
        Group = group;
        Code = code;
        Name = name;
        ShortName = shortName;
        NumberCode = numberCode;
        Telephone = telephone;
        Fax = fax;
        Email = email;
        AreaCode = areaCode;
        PostCode = postCode;
        CurrencyCode = currencyCode;
        Address = address;
        BillingAddress = billingAddress;
        Sort = sort;
        Remark = remark;
    }

    /// <summary>
    /// 区域(枚举名: Domestic / International)
    /// </summary>
    public string Region { get; private set; }

    /// <summary>
    /// 组别(枚举名, 可空)
    /// </summary>
    public string? Group { get; private set; }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 简称(可空)
    /// </summary>
    public string? ShortName { get; private set; }

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? NumberCode { get; private set; }

    /// <summary>
    /// 电话号码(可空)
    /// </summary>
    public string? Telephone { get; private set; }

    /// <summary>
    /// 传真(可空)
    /// </summary>
    public string? Fax { get; private set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// 地区代码(可空)
    /// </summary>
    public string? AreaCode { get; private set; }

    /// <summary>
    /// 邮政编码(可空)
    /// </summary>
    public string? PostCode { get; private set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyCode { get; private set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; private set; }

    /// <summary>
    /// 账户地址(可空)
    /// </summary>
    public string? BillingAddress { get; private set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入公司处理器: 币种代码换Id, 走领域服务的 importGenerate 语义
/// </summary>
[TransientService]
public sealed class ImportCompanyCommandHandler : ICommandHandler<ImportCompanyCommand>
{
    private readonly ICompanyDomainService _domainService;
    private readonly ICompanyRepository _repository;
    private readonly ICurrencyRepository _currencyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">公司领域服务</param>
    /// <param name="repository">公司仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    public ImportCompanyCommandHandler(ICompanyDomainService domainService, ICompanyRepository repository, ICurrencyRepository currencyRepository)
    {
        _domainService = domainService;
        _repository = repository;
        _currencyRepository = currencyRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportCompanyCommand command, CancellationToken cancellationToken)
    {
        Currency currency = await _currencyRepository.GetByCodeAsync(command.CurrencyCode, cancellationToken)
            ?? throw new UserFriendlyException($"币种{command.CurrencyCode}不存在!");

        Company company = await _domainService.ImportGenerateAsync(
            command.Region,
            command.Group,
            command.Code,
            command.Name,
            command.ShortName,
            command.NumberCode,
            command.Telephone,
            command.Fax,
            command.Email,
            command.AreaCode,
            command.PostCode,
            currency.Id,
            command.Address,
            command.BillingAddress,
            command.Sort,
            command.Remark,
            cancellationToken
        );

        if (company.Id == 0)
        {
            await _repository.InsertAsync(company, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(company, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
