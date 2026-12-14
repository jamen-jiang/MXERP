using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Companies;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Companies.Commands;

/// <summary>
/// 修改公司命令(对应 Java 的 ModifyCompanyCommand)
/// </summary>
/// <remarks>继承 <see cref="AddCompanyCommand"/>, 只多一个 Id, 与 Java 的 ModifyCompanyCommand extends AddCompanyCommand 一致。</remarks>
public sealed class ModifyCompanyCommand : AddCompanyCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">公司Id</param>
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
    public ModifyCompanyCommand(
        long id,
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
        : base(region, group, code, name, shortName, numberCode, telephone, fax, email, areaCode, postCode, currencyId, address, billingAddress, sort, remark, companyContacts)
    {
        Id = id;
    }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改公司处理器: 走领域服务改聚合 -> 同步联系人 -> 落库
/// </summary>
/// <remarks>命令继承自 <see cref="AddCompanyCommand"/>, 因此也带返回值, 返回被修改的公司Id。</remarks>
[TransientService]
public sealed class ModifyCompanyCommandHandler : ICommandHandler<ModifyCompanyCommand, long>
{
    private readonly ICompanyDomainService _domainService;
    private readonly ICompanyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">公司领域服务</param>
    /// <param name="repository">公司仓储</param>
    public ModifyCompanyCommandHandler(ICompanyDomainService domainService, ICompanyRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Company, "command.Id")]
    public async Task<long> HandleAsync(ModifyCompanyCommand command, CancellationToken cancellationToken)
    {
        Company company = await _domainService.ModifyAsync(
            command.Id,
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
        await _repository.UpdateAsync(company, autoSave: true, cancellationToken: cancellationToken);

        return company.Id;
    }
}
