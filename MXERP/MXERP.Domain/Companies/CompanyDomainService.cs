using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Companies;

[ScopedService]
public class CompanyDomainService
{
    private readonly CompanyFactory _factory;
    private readonly ICompanyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">公司工厂</param>
    /// <param name="repository">仓储</param>
    public CompanyDomainService(CompanyFactory factory, ICompanyRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改公司(按Id查询后修改)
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回公司</returns>
    public async Task<Company> ModifyAsync(long id, string region, string? group, string code, string name, string? shortName, string? numberCode, string? telephone, string? fax, string? email, string? areaCode, string? postCode, long currencyId, string? address, string? billingAddress, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        Company? company = await _repository.FindAsync(id, cancellationToken);
        if (company is null)
        {
            throw new UserFriendlyException("公司不存在!");
        }

        await ModifyAsync(company, region, group, code, name, shortName, numberCode, telephone, fax, email, areaCode, postCode, currencyId, address, billingAddress, sort, remark, cancellationToken);
        return company;
    }

    /// <summary>
    /// 修改公司(使用已有聚合)
    /// </summary>
    /// <param name="company">公司聚合</param>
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
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Company company, string region, string? group, string code, string name, string? shortName, string? numberCode, string? telephone, string? fax, string? email, string? areaCode, string? postCode, long currencyId, string? address, string? billingAddress, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, company.Id, cancellationToken))
        {
            throw new UserFriendlyException($"公司代码{code}已存在!");
        }

        company.Modify(region, group, code, name, shortName, numberCode, telephone, fax, email, areaCode, postCode, currencyId, address, billingAddress, sort, remark);
    }

    /// <summary>
    /// 导入生成: 公司存在则修改, 不存在则创建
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回公司</returns>
    public async Task<Company> ImportGenerateAsync(string region, string? group, string code, string name, string? shortName, string? numberCode, string? telephone, string? fax, string? email, string? areaCode, string? postCode, long currencyId, string? address, string? billingAddress, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        Company? company = await _repository.GetByCodeAsync(code, cancellationToken);
        if (company is null)
        {
            company = await _factory.CreateAsync(region, group, code, name, shortName, numberCode, telephone, fax, email, areaCode, postCode, currencyId, address, billingAddress, sort, remark, cancellationToken);
        }
        else
        {
            await ModifyAsync(company, region, group, code, name, shortName, numberCode, telephone, fax, email, areaCode, postCode, currencyId, address, billingAddress, sort, remark, cancellationToken);
        }

        return company;
    }

    /// <summary>
    /// 同步联系人列表(按姓名匹配)
    /// </summary>
    /// <param name="company">公司</param>
    /// <param name="contacts">目标联系人列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncCompanyContactsAsync(Company company, List<CompanyContactData>? contacts, CancellationToken cancellationToken = default)
    {
        List<CompanyContactData> target = contacts ?? new List<CompanyContactData>();

        HashSet<string> names = new(StringComparer.Ordinal);
        foreach (CompanyContactData data in target)
        {
            if (!names.Add(data.Name))
            {
                throw new UserFriendlyException($"联系人 {data.Name} 已存在!");
            }
        }

        IEnumerable<CompanyContact> toRemoves = company.CompanyContacts.Where(c => !names.Contains(c.Name));
        foreach (CompanyContact item in toRemoves)
        {
            company.DeleteContact(item.Id);
        }

        Dictionary<string, long> existingDict = company.CompanyContacts
            .GroupBy(x => x.Name, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (CompanyContactData item in target)
        {
            if (existingDict.TryGetValue(item.Name, out long id))
            {
                company.ModifyContact(id, item.Telephone, item.Area, item.Address);
            }
            else
            {
                company.AddContact(item.Name, item.Telephone, item.Area, item.Address);
            }
        }

        return Task.CompletedTask;
    }
}
