using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Commands;

/// <summary>
/// 导入供应商命令: 不存在则新建, 存在则修改(对应 Java 的 ImportSupplierCommand)
/// </summary>
/// <remarks>
/// 税率用代码而非Id: Excel 里填的是税率代码, 由处理器换成Id。
/// </remarks>
public sealed class ImportSupplierCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">供应商代码</param>
    /// <param name="oldCode">供应商旧代码(可空)</param>
    /// <param name="name">供应商名称</param>
    /// <param name="number">数字代码(可空)</param>
    /// <param name="shortName">供应商简称(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="telephone">电话号码(可空)</param>
    /// <param name="fax">传真(可空)</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="contactPerson">负责人(可空)</param>
    /// <param name="taxRateCode">税率代码(可空)</param>
    /// <param name="payMode">支付方式(可空)</param>
    /// <param name="deliveryMode">交货方式(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public ImportSupplierCommand(
        string code,
        string? oldCode,
        string name,
        string? number,
        string? shortName,
        string? address,
        string? telephone,
        string? fax,
        string? email,
        string? contactPerson,
        string? taxRateCode,
        string? payMode,
        string? deliveryMode,
        string? remark)
    {
        Code = code;
        OldCode = oldCode;
        Name = name;
        Number = number;
        ShortName = shortName;
        Address = address;
        Telephone = telephone;
        Fax = fax;
        Email = email;
        ContactPerson = contactPerson;
        TaxRateCode = taxRateCode;
        PayMode = payMode;
        DeliveryMode = deliveryMode;
        Remark = remark;
    }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 供应商旧代码(可空)
    /// </summary>
    public string? OldCode { get; private set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? Number { get; private set; }

    /// <summary>
    /// 供应商简称(可空)
    /// </summary>
    public string? ShortName { get; private set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; private set; }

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
    /// 负责人(可空)
    /// </summary>
    public string? ContactPerson { get; private set; }

    /// <summary>
    /// 税率代码(可空)
    /// </summary>
    public string? TaxRateCode { get; private set; }

    /// <summary>
    /// 支付方式(可空)
    /// </summary>
    public string? PayMode { get; private set; }

    /// <summary>
    /// 交货方式(可空)
    /// </summary>
    public string? DeliveryMode { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入供应商处理器: 税率代码换Id -> 不存在则建, 存在则改 -> 落库
/// </summary>
[TransientService]
public sealed class ImportSupplierCommandHandler : ICommandHandler<ImportSupplierCommand>
{
    private readonly ITaxRateRepository _taxRateRepository;
    private readonly ISupplierDomainService _domainService;
    private readonly ISupplierRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="taxRateRepository">税率仓储</param>
    /// <param name="domainService">供应商领域服务</param>
    /// <param name="repository">供应商仓储</param>
    public ImportSupplierCommandHandler(
        ITaxRateRepository taxRateRepository,
        ISupplierDomainService domainService,
        ISupplierRepository repository)
    {
        _taxRateRepository = taxRateRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSupplierCommand command, CancellationToken cancellationToken)
    {
        // 1. 解析税率代码(可空) -> Id
        long? taxRateId = null;
        if (!command.TaxRateCode.IsNullOrWhiteSpace())
        {
            TaxRate taxRate = await _taxRateRepository.GetByCodeAsync(command.TaxRateCode!, cancellationToken)
                ?? throw new UserFriendlyException($"税率{command.TaxRateCode}不存在!");

            taxRateId = taxRate.Id;
        }

        // 2. 委托领域服务(传 Id)
        Supplier supplier = await _domainService.ImportGenerateAsync(
            command.Code,
            command.OldCode,
            command.Name,
            command.Number,
            command.ShortName,
            command.Address,
            command.Telephone,
            command.Fax,
            command.Email,
            command.ContactPerson,
            taxRateId,
            command.PayMode,
            command.DeliveryMode,
            command.Remark,
            cancellationToken
        );

        // 3. 保存: Id 为 0 说明是新建
        if (supplier.Id == 0)
        {
            await _repository.InsertAsync(supplier, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(supplier, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
