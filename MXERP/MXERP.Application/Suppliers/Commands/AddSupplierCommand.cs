using MXERP.Domain.Suppliers;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Commands;

/// <summary>
/// 添加供应商命令: 返回新供应商Id(对应 Java 的 AddSupplierCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifySupplierCommand extends AddSupplierCommand。
/// </remarks>
public class AddSupplierCommand : ICommand<long>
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
    /// <param name="taxRateId">税率Id(可空)</param>
    /// <param name="payMode">支付方式(可空)</param>
    /// <param name="deliveryMode">交货方式(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public AddSupplierCommand(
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
        long? taxRateId,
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
        TaxRateId = taxRateId;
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
    /// 税率Id(可空)
    /// </summary>
    public long? TaxRateId { get; private set; }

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
/// 添加供应商处理器: 建聚合 -> 落库, 与 Java 侧 AddSupplierCommandHandler 一致
/// </summary>
[TransientService]
public sealed class AddSupplierCommandHandler : ICommandHandler<AddSupplierCommand, long>
{
    private readonly ISupplierFactory _factory;
    private readonly ISupplierRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">供应商工厂</param>
    /// <param name="repository">供应商仓储</param>
    public AddSupplierCommandHandler(ISupplierFactory factory, ISupplierRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddSupplierCommand command, CancellationToken cancellationToken)
    {
        Supplier supplier = await _factory.CreateAsync(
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
            command.TaxRateId,
            command.PayMode,
            command.DeliveryMode,
            command.Remark,
            cancellationToken
        );

        await _repository.InsertAsync(supplier, autoSave: true, cancellationToken: cancellationToken);

        return supplier.Id;
    }
}
