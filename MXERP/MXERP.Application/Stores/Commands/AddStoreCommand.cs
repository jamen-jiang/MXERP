using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Stores.Commands;

/// <summary>
/// 添加门店命令: 返回新门店Id(对应 Java 的 AddStoreCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyStoreCommand extends AddStoreCommand。
/// </remarks>
public class AddStoreCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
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
    /// <param name="convertCode">转换代码(可空)</param>
    /// <param name="address">门店地址(可空)</param>
    /// <param name="billingAddress">门店账户地址(可空)</param>
    /// <param name="storeContacts">门店联系人列表(可空)</param>
    public AddStoreCommand(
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
    {
        CustomerGroupId = customerGroupId;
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
        StoreContacts = storeContacts ?? new List<StoreContactPayload>();
    }

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; private set; }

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

    /// <summary>
    /// 门店联系人列表
    /// </summary>
    public List<StoreContactPayload> StoreContacts { get; private set; }
}

/// <summary>
/// 添加门店处理器: 建聚合 -> 同步联系人 -> 落库, 与 Java 侧 AddStoreCommandHandler 一致
/// </summary>
[TransientService]
public sealed class AddStoreCommandHandler : ICommandHandler<AddStoreCommand, long>
{
    private readonly StoreFactory _factory;
    private readonly StoreDomainService _domainService;
    private readonly IStoreRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">门店工厂</param>
    /// <param name="domainService">门店领域服务</param>
    /// <param name="repository">门店仓储</param>
    public AddStoreCommandHandler(StoreFactory factory, StoreDomainService domainService, IStoreRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddStoreCommand command, CancellationToken cancellationToken)
    {
        Store store = await _factory.CreateAsync(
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
        await _repository.InsertAsync(store, autoSave: true, cancellationToken: cancellationToken);

        return store.Id;
    }
}
