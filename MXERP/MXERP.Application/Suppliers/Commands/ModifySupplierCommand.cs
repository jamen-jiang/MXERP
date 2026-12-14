using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Suppliers;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Commands;

/// <summary>
/// 修改供应商命令(对应 Java 的 ModifySupplierCommand extends AddSupplierCommand)
/// </summary>
public sealed class ModifySupplierCommand : AddSupplierCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">供应商Id</param>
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
    public ModifySupplierCommand(
        long id,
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
        : base(
            code,
            oldCode,
            name,
            number,
            shortName,
            address,
            telephone,
            fax,
            email,
            contactPerson,
            taxRateId,
            payMode,
            deliveryMode,
            remark)
    {
        Id = id;
    }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改供应商处理器: 领域服务改聚合 -> 落库
/// </summary>
[TransientService]
public sealed class ModifySupplierCommandHandler : ICommandHandler<ModifySupplierCommand, long>
{
    private readonly ISupplierDomainService _domainService;
    private readonly ISupplierRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">供应商领域服务</param>
    /// <param name="repository">供应商仓储</param>
    public ModifySupplierCommandHandler(ISupplierDomainService domainService, ISupplierRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Supplier, "command.Id")]
    public async Task<long> HandleAsync(ModifySupplierCommand command, CancellationToken cancellationToken)
    {
        Supplier supplier = await _domainService.ModifyAsync(
            command.Id,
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

        await _repository.UpdateAsync(supplier, autoSave: true, cancellationToken: cancellationToken);

        return supplier.Id;
    }
}
