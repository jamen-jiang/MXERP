using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Attachments;
using MXERP.Domain.Attributes;

namespace MXERP.Domain.Spus;

/// <summary>
/// 产品领域服务
/// </summary>
[ScopedService]
public class SpuDomainService
{
    private readonly ISpuRepository _spuRepository;
    private readonly IAttributeRepository _attributeRepository;
    private readonly IAttachmentRepository _attachmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="attributeRepository">属性仓储</param>
    /// <param name="attachmentRepository">附件仓储</param>
    public SpuDomainService(ISpuRepository spuRepository, IAttributeRepository attributeRepository, IAttachmentRepository attachmentRepository)
    {
        _spuRepository = spuRepository;
        _attributeRepository = attributeRepository;
        _attachmentRepository = attachmentRepository;
    }

    /// <summary>
    /// 创建产品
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品聚合</returns>
    public async Task<Spu> CreateAsync(string productType, string? group, long supplierId, long? brandId, string code, string name, string? description, decimal purchasePrice, long currencyId, long unitId, long? taxRateId, decimal? moq, string? remark, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? companyIds, IReadOnlyCollection<long>? attachmentIds, CancellationToken cancellationToken = default)
    {
        if (await _spuRepository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"产品代码{code}已存在!");
        }

        await ValidateAttributesAsync(productType, attributes, cancellationToken);
        return new Spu(productType, group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, attachmentIds);
    }

    /// <summary>
    /// 导入生成产品(存在则修改, 不存在则新建)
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品聚合</returns>
    public async Task<Spu> ImportCreateAsync(string productType, string? group, long supplierId, long? brandId, string code, string name, string? description, decimal purchasePrice, long currencyId, long unitId, long? taxRateId, decimal? moq, string? remark, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? companyIds, CancellationToken cancellationToken = default)
    {
        Spu? model = await _spuRepository.GetByProductTypeAndCodeAsync(productType, code, cancellationToken);
        if (model == null)
        {
            model = await CreateAsync(productType, group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, null, cancellationToken);
        }
        else
        {
            List<Attachment> attachments = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(nameof(AttachmentOwnerTypeEnum.Spu), model.Id, cancellationToken);
            await ModifyAsync(model, group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, attachments.Select(x => x.Id).ToList(), cancellationToken);
        }

        return model;
    }

    /// <summary>
    /// 修改产品(按Id查询后修改)
    /// </summary>
    /// <param name="id">产品Id</param>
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品聚合</returns>
    public async Task<Spu> ModifyAsync(long id, string? group, long supplierId, long? brandId, string code, string name, string? description, decimal purchasePrice, long currencyId, long unitId, long? taxRateId, decimal? moq, string? remark, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? companyIds, IReadOnlyCollection<long>? attachmentIds, CancellationToken cancellationToken = default)
    {
        Spu? model = await _spuRepository.FindAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("产品不存在!");
        }

        await ModifyAsync(model, group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, attachmentIds, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改产品(使用已有聚合)
    /// </summary>
    /// <param name="spu">产品聚合</param>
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
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Spu spu, string? group, long supplierId, long? brandId, string code, string name, string? description, decimal purchasePrice, long currencyId, long unitId, long? taxRateId, decimal? moq, string? remark, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? companyIds, IReadOnlyCollection<long>? attachmentIds, CancellationToken cancellationToken = default)
    {
        if (await _spuRepository.IsExistByCodeExcludeIdAsync(code, spu.Id, cancellationToken))
        {
            throw new UserFriendlyException($"产品代码{code}已存在!");
        }

        await ValidateAttributesAsync(spu.ProductType, attributes, cancellationToken);
        spu.Modify(group, supplierId, brandId, code, name, description, purchasePrice, currencyId, unitId, taxRateId, moq, remark, attributes, companyIds, attachmentIds);
    }

    /// <summary>
    /// 校验属性存在性
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="attributes">属性值</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ValidateAttributesAsync(string productType, SortedDictionary<string, object?>? attributes, CancellationToken cancellationToken)
    {
        if (attributes == null)
        {
            return;
        }

        foreach (string attributeCode in attributes.Keys)
        {
            if (!await _attributeRepository.IsExistByProductTypeAndEntityTypeAndCodeExcludeIdAsync(productType, nameof(EntityTypeEnum.Spu), attributeCode, null, cancellationToken))
            {
                throw new UserFriendlyException($"属性{attributeCode}不存在!");
            }
        }
    }
}
