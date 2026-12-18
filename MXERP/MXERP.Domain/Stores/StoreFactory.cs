using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Stores;

[ScopedService]
public class StoreFactory
{
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public StoreFactory(IStoreRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建门店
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
    public async Task<Store> CreateAsync(long customerGroupId, string code, string name, string? shortName, string? number, string? invoiceTitle, string? telephone, string? fax, string? email, string? cityCode, string? cityName, string? areaCode, string? postCode, string? logisticsCode, string? logisticsName, string? signer, string? convertCode, string? address, string? billingAddress, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"门店代码{code}已存在!");
        }

        return new Store(customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress);
    }
}
