using MXERP.Domain.Companies;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Stores.Commands;

/// <summary>
/// 导入门店命令: 不存在则新建, 存在则修改(对应 Java 的 ImportStoreCommand)
/// </summary>
/// <remarks>
/// 公司用代码而非Id: Excel 里填的是公司代码, 由处理器换成Id。
/// </remarks>
public sealed class ImportStoreCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyCode">公司代码(可空)</param>
    /// <param name="code">门店代码</param>
    /// <param name="name">门店名称</param>
    /// <param name="shortName">门店简称(可空)</param>
    /// <param name="number">门店编号(可空)</param>
    /// <param name="invoiceTitle">发票抬头(可空)</param>
    /// <param name="telephone">电话号码(可空)</param>
    /// <param name="fax">传真(可空)</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="cityCode">区号代码(可空)</param>
    /// <param name="cityName">区号名称(可空)</param>
    /// <param name="areaCode">地区代码(可空)</param>
    /// <param name="postCode">邮政编码(可空)</param>
    /// <param name="logisticsCode">物流代码(可空)</param>
    /// <param name="logisticsName">物流名称(可空)</param>
    /// <param name="signer">代表人(可空)</param>
    /// <param name="convertCode">转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    public ImportStoreCommand(
        string? companyCode,
        string code,
        string name,
        string? shortName,
        string? number,
        string? invoiceTitle,
        string? telephone,
        string? fax,
        string? email,
        string? cityCode,
        string? cityName,
        string? areaCode,
        string? postCode,
        string? logisticsCode,
        string? logisticsName,
        string? signer,
        string? convertCode,
        string? address,
        string? billingAddress)
    {
        CompanyCode = companyCode;
        Code = code;
        Name = name;
        ShortName = shortName;
        Number = number;
        InvoiceTitle = invoiceTitle;
        Telephone = telephone;
        Fax = fax;
        Email = email;
        CityCode = cityCode;
        CityName = cityName;
        AreaCode = areaCode;
        PostCode = postCode;
        LogisticsCode = logisticsCode;
        LogisticsName = logisticsName;
        Signer = signer;
        ConvertCode = convertCode;
        Address = address;
        BillingAddress = billingAddress;
    }

    /// <summary>
    /// 公司代码(可空)
    /// </summary>
    public string? CompanyCode { get; private set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 门店名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 门店简称(可空)
    /// </summary>
    public string? ShortName { get; private set; }

    /// <summary>
    /// 门店编号(可空)
    /// </summary>
    public string? Number { get; private set; }

    /// <summary>
    /// 发票抬头(可空)
    /// </summary>
    public string? InvoiceTitle { get; private set; }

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
    /// 区号代码(可空)
    /// </summary>
    public string? CityCode { get; private set; }

    /// <summary>
    /// 区号名称(可空)
    /// </summary>
    public string? CityName { get; private set; }

    /// <summary>
    /// 地区代码(可空)
    /// </summary>
    public string? AreaCode { get; private set; }

    /// <summary>
    /// 邮政编码(可空)
    /// </summary>
    public string? PostCode { get; private set; }

    /// <summary>
    /// 物流代码(可空)
    /// </summary>
    public string? LogisticsCode { get; private set; }

    /// <summary>
    /// 物流名称(可空)
    /// </summary>
    public string? LogisticsName { get; private set; }

    /// <summary>
    /// 代表人(可空)
    /// </summary>
    public string? Signer { get; private set; }

    /// <summary>
    /// 转换代码(可空)
    /// </summary>
    public string? ConvertCode { get; private set; }

    /// <summary>
    /// 门店地址(可空)
    /// </summary>
    public string? Address { get; private set; }

    /// <summary>
    /// 门店账户地址(可空)
    /// </summary>
    public string? BillingAddress { get; private set; }
}

/// <summary>
/// 导入门店处理器: 公司代码换Id -> 不存在则建, 存在则改 -> 落库
/// </summary>
[TransientService]
public sealed class ImportStoreCommandHandler : ICommandHandler<ImportStoreCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IStoreDomainService _domainService;
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="domainService">门店领域服务</param>
    /// <param name="repository">门店仓储</param>
    public ImportStoreCommandHandler(ICompanyRepository companyRepository, IStoreDomainService domainService, IStoreRepository repository)
    {
        _companyRepository = companyRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportStoreCommand command, CancellationToken cancellationToken)
    {
        Company company = await _companyRepository.GetByCodeAsync(command.CompanyCode ?? string.Empty, cancellationToken)
            ?? throw new UserFriendlyException($"公司{command.CompanyCode}不存在!");

        Store store = await _domainService.ImportGenerateAsync(
            company.Id,
            command.Code,
            command.Name,
            command.ShortName,
            command.Number,
            command.InvoiceTitle,
            command.Telephone,
            command.Fax,
            command.Email,
            command.CityCode,
            command.CityName,
            command.AreaCode,
            command.PostCode,
            command.LogisticsCode,
            command.LogisticsName,
            command.Signer,
            command.ConvertCode,
            command.Address,
            command.BillingAddress,
            cancellationToken
        );

        if (store.Id == 0)
        {
            await _repository.InsertAsync(store, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(store, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
