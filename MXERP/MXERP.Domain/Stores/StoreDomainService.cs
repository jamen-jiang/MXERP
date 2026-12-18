using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Stores;

[ScopedService]
public class StoreDomainService
{
    private readonly StoreFactory _factory;
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">门店工厂</param>
    /// <param name="repository">仓储</param>
    public StoreDomainService(StoreFactory factory, IStoreRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改门店(按Id查询后修改)
    /// </summary>
    /// <param name="id">门店Id</param>
    /// <param name="customerGroupId">客户分组Id</param>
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
    /// <param name="convertCode">门店转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回门店</returns>
    public async Task<Store> ModifyAsync(long id, long customerGroupId, string code, string name, string? shortName, string? number, string? invoiceTitle, string? telephone, string? fax, string? email, string? cityCode, string? cityName, string? areaCode, string? postCode, string? logisticsCode, string? logisticsName, string? signer, string? convertCode, string? address, string? billingAddress, CancellationToken cancellationToken = default)
    {
        Store? store = await _repository.FindAsync(id, cancellationToken);
        if (store is null)
        {
            throw new UserFriendlyException("门店不存在!");
        }

        await ModifyAsync(store, customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress, cancellationToken);
        return store;
    }

    /// <summary>
    /// 修改门店(使用已有聚合)
    /// </summary>
    /// <param name="store">门店聚合</param>
    /// <param name="customerGroupId">客户分组Id</param>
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
    /// <param name="convertCode">门店转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Store store, long customerGroupId, string code, string name, string? shortName, string? number, string? invoiceTitle, string? telephone, string? fax, string? email, string? cityCode, string? cityName, string? areaCode, string? postCode, string? logisticsCode, string? logisticsName, string? signer, string? convertCode, string? address, string? billingAddress, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, store.Id, cancellationToken))
        {
            throw new UserFriendlyException($"门店代码{code}已存在!");
        }

        store.Modify(customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress);
    }

    /// <summary>
    /// 导入生成: 门店存在则修改, 不存在则创建
    /// </summary>
    /// <param name="customerGroupId">客户分组Id</param>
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
    /// <param name="convertCode">门店转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回门店</returns>
    public async Task<Store> ImportGenerateAsync(long customerGroupId, string code, string name, string? shortName, string? number, string? invoiceTitle, string? telephone, string? fax, string? email, string? cityCode, string? cityName, string? areaCode, string? postCode, string? logisticsCode, string? logisticsName, string? signer, string? convertCode, string? address, string? billingAddress, CancellationToken cancellationToken = default)
    {
        Store? store = await _repository.GetByCodeAsync(code, cancellationToken);
        if (store is null)
        {
            store = await _factory.CreateAsync(customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress, cancellationToken);
        }
        else
        {
            await ModifyAsync(store, customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress, cancellationToken);
        }

        return store;
    }

    /// <summary>
    /// 同步联系人列表(按姓名匹配)
    /// </summary>
    /// <param name="store">门店</param>
    /// <param name="contacts">目标联系人列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncStoreContactsAsync(Store store, List<StoreContactData>? contacts, CancellationToken cancellationToken = default)
    {
        List<StoreContactData> target = contacts ?? new List<StoreContactData>();

        HashSet<string> names = new(StringComparer.Ordinal);
        foreach (StoreContactData data in target)
        {
            if (!names.Add(data.Name))
            {
                throw new UserFriendlyException($"联系人 {data.Name} 已存在!");
            }
        }

        IEnumerable<StoreContact> toRemoves = store.StoreContacts.Where(c => !names.Contains(c.Name));
        foreach (StoreContact item in toRemoves)
        {
            store.DeleteContact(item.Id);
        }

        Dictionary<string, long> existingDict = store.StoreContacts
            .GroupBy(x => x.Name, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (StoreContactData item in target)
        {
            if (existingDict.TryGetValue(item.Name, out long id))
            {
                store.ModifyContact(id, item.CompanyId, item.Telephone, item.Area, item.Address);
            }
            else
            {
                store.AddContact(item.Name, item.CompanyId, item.Telephone, item.Area, item.Address);
            }
        }

        return Task.CompletedTask;
    }
}
