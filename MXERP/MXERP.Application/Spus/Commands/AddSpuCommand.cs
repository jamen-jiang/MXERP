using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Spus.Commands;

/// <summary>
/// 新增产品命令
/// </summary>
public class AddSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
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
    public AddSpuCommand(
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
    {
        ProductType = productType;
        Group = group;
        SupplierId = supplierId;
        BrandId = brandId;
        Code = code;
        Name = name;
        Description = description;
        PurchasePrice = purchasePrice;
        CurrencyId = currencyId;
        UnitId = unitId;
        TaxRateId = taxRateId;
        Moq = moq;
        Remark = remark;
        Attributes = attributes;
        CompanyIds = companyIds;
        AttachmentIds = attachmentIds;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 组别
    /// </summary>
    public string? Group { get; private set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; private set; }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long? BrandId { get; private set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal PurchasePrice { get; private set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; private set; }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long UnitId { get; private set; }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long? TaxRateId { get; private set; }

    /// <summary>
    /// 起订量
    /// </summary>
    public decimal? Moq { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; private set; }

    /// <summary>
    /// 公司Id集合
    /// </summary>
    public List<long>? CompanyIds { get; private set; }

    /// <summary>
    /// 附件Id集合
    /// </summary>
    public List<long>? AttachmentIds { get; private set; }
}

/// <summary>
/// 新增产品命令处理器
/// </summary>
[TransientService]
public sealed class AddSpuCommandHandler : ICommandHandler<AddSpuCommand>
{
    private readonly SpuDomainService _domainService;
    private readonly ISpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">产品领域服务</param>
    /// <param name="repository">产品仓储</param>
    public AddSpuCommandHandler(SpuDomainService domainService, ISpuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Spu model = await _domainService.CreateAsync(
            command.ProductType,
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

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
