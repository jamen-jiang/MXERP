using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSkus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 修改销售SKU命令
/// </summary>
public sealed class ModifySalesSkuCommand : AddSalesSkuCommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifySalesSkuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public ModifySalesSkuCommand(long id, string productType, long salesSpuId, string? opc, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
        : base(productType, salesSpuId, opc, specAttributes, otherAttributes)
    {
        Id = id;
    }

    /// <summary>
    /// 销售SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改销售SKU命令处理器
/// </summary>
[TransientService]
public sealed class ModifySalesSkuCommandHandler : ICommandHandler<ModifySalesSkuCommand>
{
    private readonly ISalesSkuDomainService _domainService;
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售SKU领域服务</param>
    /// <param name="repository">销售SKU仓储</param>
    public ModifySalesSkuCommandHandler(ISalesSkuDomainService domainService, ISalesSkuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSku, "command.Id")]
    public async Task HandleAsync(ModifySalesSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSku model = await _domainService.ModifyAsync(
            command.Id,
            command.Opc,
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
