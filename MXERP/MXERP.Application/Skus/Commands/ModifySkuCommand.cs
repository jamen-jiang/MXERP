using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Skus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Skus.Commands;

/// <summary>
/// 修改SKU命令
/// </summary>
public sealed class ModifySkuCommand : AddSkuCommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifySkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">SKU Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public ModifySkuCommand(long id, string productType, long spuId, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
        : base(productType, spuId, opc, purchasePrice, currencyId, unitId, taxRateId, moq, specAttributes, otherAttributes)
    {
        Id = id;
    }

    /// <summary>
    /// SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改SKU命令处理器
/// </summary>
[TransientService]
public sealed class ModifySkuCommandHandler : ICommandHandler<ModifySkuCommand>
{
    private readonly ISkuDomainService _domainService;
    private readonly ISkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">SKU领域服务</param>
    /// <param name="repository">SKU仓储</param>
    public ModifySkuCommandHandler(ISkuDomainService domainService, ISkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Sku, "command.Id")]
    public async Task HandleAsync(ModifySkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Sku model = await _domainService.ModifyAsync(
            command.Id,
            command.Opc,
            command.PurchasePrice,
            command.CurrencyId,
            command.UnitId,
            command.TaxRateId,
            command.Moq,
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
