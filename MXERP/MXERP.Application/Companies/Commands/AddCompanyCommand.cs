using MXERP.Domain.Companies;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Companies.Commands;

/// <summary>
/// 添加公司命令: 返回新公司Id(对应 Java 的 AddCompanyCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyCompanyCommand extends AddCompanyCommand。
/// </remarks>
public class AddCompanyCommand : ICommand<long>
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
    /// <param name="currencyId">币种Id</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="billingAddress">账户地址(可空)</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="companyContacts">联系人列表(可空)</param>
    public AddCompanyCommand(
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
        long currencyId,
        string? address,
        string? billingAddress,
        int? sort,
        string? remark,
        List<CompanyContactPayload>? companyContacts)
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
        CurrencyId = currencyId;
        Address = address;
        BillingAddress = billingAddress;
        Sort = sort;
        Remark = remark;
        CompanyContacts = companyContacts ?? new List<CompanyContactPayload>();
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
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; private set; }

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

    /// <summary>
    /// 联系人列表
    /// </summary>
    public List<CompanyContactPayload> CompanyContacts { get; private set; }
}

/// <summary>
/// 添加公司处理器: 建聚合 -> 同步联系人 -> 落库, 与 Java 侧 AddCompanyCommandHandler 一致
/// </summary>
[TransientService]
public sealed class AddCompanyCommandHandler : ICommandHandler<AddCompanyCommand, long>
{
    private readonly ICompanyFactory _factory;
    private readonly ICompanyDomainService _domainService;
    private readonly ICompanyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">公司工厂</param>
    /// <param name="domainService">公司领域服务</param>
    /// <param name="repository">公司仓储</param>
    public AddCompanyCommandHandler(ICompanyFactory factory, ICompanyDomainService domainService, ICompanyRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddCompanyCommand command, CancellationToken cancellationToken)
    {
        Company company = await _factory.CreateAsync(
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
            command.CurrencyId,
            command.Address,
            command.BillingAddress,
            command.Sort,
            command.Remark,
            cancellationToken
        );

        List<CompanyContactData> contacts = command.CompanyContacts
            .Select(x => new CompanyContactData(x.Name, x.Telephone, x.Area, x.Address))
            .ToList();

        await _domainService.SyncCompanyContactsAsync(company, contacts, cancellationToken);
        await _repository.InsertAsync(company, autoSave: true, cancellationToken: cancellationToken);

        return company.Id;
    }
}
