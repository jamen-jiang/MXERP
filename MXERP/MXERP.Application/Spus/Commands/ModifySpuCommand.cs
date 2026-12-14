using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Spus.Commands;

/// <summary>
/// 修改产品命令
/// </summary>
public sealed class ModifySpuCommand : AddSpuCommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifySpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">产品Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="group">组别</param>
    /// <param name="supplierId">供应商Id</param>
    /// <param name="brandId">品牌Id</param>
    /// <param name="code">产品代码</param>
    /// <param name="name">产品名称</param>
    /// <param name="description">产品描述</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="remark">备注</param>
    /// <param name="attributes">属性值</param>
    /// <param name="companyIds">公司Id集合</param>
    /// <param name="attachmentIds">附件Id集合</param>
    public ModifySpuCommand(
        long id,
        string productType,
        string? group,
        long supplierId,
        long? brandId,
        string code,
        string name,
        string? description,
        decimal purchasePrice,
        long currencyId,
        long unitId,
        long? taxRateId,
        decimal? moq,
        string? remark,
        SortedDictionary<string, object?>? attributes,
        List<long>? companyIds,
        List<long>? attachmentIds)
        : base(productType, group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, attachmentIds)
    {
        Id = id;
    }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改产品命令处理器
/// </summary>
[TransientService]
public sealed class ModifySpuCommandHandler : ICommandHandler<ModifySpuCommand>
{
    private readonly ISpuDomainService _domainService;
    private readonly ISpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">产品领域服务</param>
    /// <param name="repository">产品仓储</param>
    public ModifySpuCommandHandler(ISpuDomainService domainService, ISpuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Spu, "command.Id")]
    public async Task HandleAsync(ModifySpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Spu model = await _domainService.ModifyAsync(
            command.Id,
            command.Group,
            command.SupplierId,
            command.BrandId,
            command.Code,
            command.Name,
            command.Description,
            command.PurchasePrice,
            command.CurrencyId,
            command.UnitId,
            command.TaxRateId,
            command.Moq,
            command.Remark,
            command.Attributes,
            command.CompanyIds,
            command.AttachmentIds,
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
