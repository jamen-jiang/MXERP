using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Stores.Commands;

/// <summary>
/// 修改门店命令(对应 Java 的 ModifyStoreCommand)
/// </summary>
/// <remarks>继承 <see cref="AddStoreCommand"/>, 只多一个 Id, 与 Java 的 ModifyStoreCommand extends AddStoreCommand 一致。</remarks>
public sealed class ModifyStoreCommand : AddStoreCommand
{
    /// <summary>
    /// 构造器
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
    /// <param name="convertCode">转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    /// <param name="storeContacts">门店联系人列表(可空)</param>
    public ModifyStoreCommand(
        long id,
        long customerGroupId,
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
        string? billingAddress,
        List<StoreContactPayload>? storeContacts)
        : base(customerGroupId, code, name, shortName, number, invoiceTitle, telephone, fax, email, cityCode, cityName, areaCode, postCode, logisticsCode, logisticsName, signer, convertCode, address, billingAddress, storeContacts)
    {
        Id = id;
    }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改门店处理器: 走领域服务改聚合 -> 同步联系人 -> 落库
/// </summary>
[TransientService]
public sealed class ModifyStoreCommandHandler : ICommandHandler<ModifyStoreCommand, long>
{
    private readonly StoreDomainService _domainService;
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">门店领域服务</param>
    /// <param name="repository">门店仓储</param>
    public ModifyStoreCommandHandler(StoreDomainService domainService, IStoreRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Store, "command.Id")]
    public async Task<long> HandleAsync(ModifyStoreCommand command, CancellationToken cancellationToken)
    {
        Store store = await _domainService.ModifyAsync(
            command.Id,
            command.CustomerGroupId,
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

        List<StoreContactData> contacts = command.StoreContacts
            .Select(x => new StoreContactData(x.Name, x.CompanyId, x.Telephone, x.Area, x.Address))
            .ToList();

        await _domainService.SyncStoreContactsAsync(store, contacts, cancellationToken);
        await _repository.UpdateAsync(store, autoSave: true, cancellationToken: cancellationToken);

        return store.Id;
    }
}
