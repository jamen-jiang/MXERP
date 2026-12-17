using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.Spus;

namespace MXERP.Domain.Skus;

/// <summary>
/// SKU领域服务
/// </summary>
[ScopedService]
public class SkuDomainService
{
    private readonly ISkuRepository _skuRepository;
    private readonly ISpuRepository _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">SKU仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    public SkuDomainService(ISkuRepository skuRepository, ISpuRepository spuRepository)
    {
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
    }

    /// <summary>
    /// 创建SKU(入参为Id, 不解析Code)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">SpuId</param>
    /// <param name="opc">OPC</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU聚合</returns>
    public async Task<Sku> CreateAsync(string productType, long spuId, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        return await BuildSkuAsync(productType, spuId, opc, purchasePrice, currencyId, unitId, taxRateId, moq, specAttributes, otherAttributes, cancellationToken);
    }

    /// <summary>
    /// 导入生成(存在则修改, 不存在则新建)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="opc">OPC</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU聚合</returns>
    public async Task<Sku> ImportGenerateAsync(string productType, long spuId, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        Spu? spu = await _spuRepository.FindAsync(spuId, cancellationToken);
        if (spu == null)
        {
            throw new UserFriendlyException($"产品{spuId}不存在!");
        }

        string signature = Sku.CalculateSignature(spu.Code, specAttributes);
        Sku? model = await _skuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
        if (model == null)
        {
            model = await BuildSkuAsync(productType, spuId, opc, purchasePrice, currencyId, unitId, taxRateId, moq, specAttributes, otherAttributes, cancellationToken);
        }
        else
        {
            await ModifyAsync(model, opc, purchasePrice, currencyId, unitId, taxRateId, moq, otherAttributes, cancellationToken);
        }

        return model;
    }

    /// <summary>
    /// 修改(按Id查询后修改)
    /// </summary>
    /// <param name="id">SKU Id</param>
    /// <param name="opc">OPC</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU聚合</returns>
    public async Task<Sku> ModifyAsync(long id, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        Sku? model = await _skuRepository.FindAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("产品Sku不存在!");
        }

        await ModifyAsync(model, opc, purchasePrice, currencyId, unitId, taxRateId, moq, otherAttributes, cancellationToken);
        return model;
    }

    /// <summary>
    /// 从Spu生成SKU(按产品类型分流)
    /// </summary>
    /// <param name="spuId">SpuId</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>需要持久化的聚合列表(含新增 + 已标记删除的)</returns>
    public async Task<List<Sku>> CreateFromSpuAsync(long spuId, CancellationToken cancellationToken = default)
    {
        Spu? spu = await _spuRepository.FindAsync(spuId, cancellationToken);
        if (spu == null)
        {
            throw new UserFriendlyException($"产品{spuId}不存在!");
        }

        List<Sku> existing = await _skuRepository.GetListBySpuIdAsync(spu.Id, cancellationToken);
        var toSave = new List<Sku>();

        if (nameof(ProductTypeEnum.Accessory) == spu.ProductType)
        {
            await CreateForAccessoryAsync(spu, existing, toSave, cancellationToken);
        }
        else if (nameof(ProductTypeEnum.EndProduct) == spu.ProductType)
        {
            await CreateForEndProductAsync(spu, existing, toSave, cancellationToken);
        }

        return toSave;
    }

    /// <summary>
    /// 构建SKU(含产品存在性、OPC唯一性、属性组合唯一性校验)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">SpuId</param>
    /// <param name="opc">OPC</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="specAttributes">关键属性(已拆分)</param>
    /// <param name="otherAttributes">非关键属性(已拆分)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU</returns>
    private async Task<Sku> BuildSkuAsync(string productType, long spuId, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken)
    {
        Spu? spu = await _spuRepository.FindAsync(spuId, cancellationToken);
        if (spu == null)
        {
            throw new UserFriendlyException($"产品{spuId}不存在!");
        }

        if (!opc.IsNullOrWhiteSpace() && await _skuRepository.IsExistBySpuIdAndOpcExcludeIdAsync(spuId, opc, null, cancellationToken))
        {
            throw new UserFriendlyException($"OPC:{opc}已存在!");
        }

        var model = new Sku(productType, spuId, spu.Code, opc, purchasePrice, currencyId, unitId, taxRateId, moq, specAttributes, otherAttributes);

        if (await _skuRepository.IsExistByAttributesSignatureAsync(model.AttributesSignature, cancellationToken))
        {
            throw new UserFriendlyException("相同属性组合的Sku已存在!");
        }

        return model;
    }

    /// <summary>
    /// 修改(使用已有聚合)
    /// </summary>
    /// <param name="model">SKU聚合</param>
    /// <param name="opc">OPC</param>
    /// <param name="purchasePrice">采购价格</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="unitId">单位Id</param>
    /// <param name="taxRateId">税率Id</param>
    /// <param name="moq">起订量</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ModifyAsync(Sku model, string? opc, decimal? purchasePrice, long? currencyId, long? unitId, long? taxRateId, decimal? moq, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken)
    {
        if (!opc.IsNullOrWhiteSpace() && await _skuRepository.IsExistBySpuIdAndOpcExcludeIdAsync(model.SpuId, opc, model.Id, cancellationToken))
        {
            throw new UserFriendlyException($"OPC:{opc}已存在!");
        }

        model.Modify(opc, purchasePrice, currencyId, unitId, taxRateId, moq, otherAttributes);
    }

    /// <summary>
    /// 辅料: 生成一个无关键属性的SKU(如已存在则跳过)
    /// </summary>
    /// <param name="spu">产品</param>
    /// <param name="existing">已有SKU列表</param>
    /// <param name="toSave">待持久化列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task CreateForAccessoryAsync(Spu spu, List<Sku> existing, List<Sku> toSave, CancellationToken cancellationToken)
    {
        string signature = Sku.CalculateSignature(spu.Code, null);
        bool exists = existing.Any(x => signature == x.AttributesSignature);
        if (!exists)
        {
            Sku model = await BuildSkuAsync(spu.ProductType, spu.Id, null, null, null, null, null, null, null, null, cancellationToken);
            toSave.Add(model);
        }
    }

    /// <summary>
    /// 成品: 按SPH/CYL组合生成, 超出区间的旧SKU标记删除
    /// </summary>
    /// <param name="spu">产品</param>
    /// <param name="existing">已有SKU列表</param>
    /// <param name="toSave">待持久化列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task CreateForEndProductAsync(Spu spu, List<Sku> existing, List<Sku> toSave, CancellationToken cancellationToken)
    {
        int minSph = GetIntAttr(spu, "MinSPH");
        int maxSph = GetIntAttr(spu, "MaxSPH");
        int minCyl = GetIntAttr(spu, "MinCYL");
        int maxCyl = GetIntAttr(spu, "MaxCYL");

        for (int sph = minSph; sph <= maxSph; sph += 25)
        {
            for (int cyl = minCyl; cyl <= maxCyl; cyl += 25)
            {
                SpecAttributeVO specAttributes = SpecAttributeVO.CreateEndProduct(sph, cyl);
                string signature = Sku.CalculateSignature(spu.Code, specAttributes);
                bool exists = existing.Any(x => signature == x.AttributesSignature);
                if (!exists)
                {
                    Sku model = await BuildSkuAsync(spu.ProductType, spu.Id, null, null, null, null, null, null, specAttributes, null, cancellationToken);
                    toSave.Add(model);
                }
            }
        }

        int skuMinSph = existing.Count == 0 ? 0 : existing.Min(x => x.SpecAttributes?.Sph ?? 0);
        int skuMaxSph = existing.Count == 0 ? 0 : existing.Max(x => x.SpecAttributes?.Sph ?? 0);
        int skuMinCyl = existing.Count == 0 ? 0 : existing.Min(x => x.SpecAttributes?.Cyl ?? 0);
        int skuMaxCyl = existing.Count == 0 ? 0 : existing.Max(x => x.SpecAttributes?.Cyl ?? 0);

        if (minSph > skuMinSph)
        {
            for (int sph = skuMinSph; sph < minSph; sph += 25)
            {
                for (int cyl = skuMinCyl; cyl <= skuMaxCyl; cyl += 25)
                {
                    RemoveByKey(existing, spu.Code, sph, cyl, toSave);
                }
            }
        }

        if (maxSph < skuMaxSph)
        {
            for (int sph = skuMaxSph; sph > maxSph; sph -= 25)
            {
                for (int cyl = skuMinCyl; cyl <= skuMaxCyl; cyl += 25)
                {
                    RemoveByKey(existing, spu.Code, sph, cyl, toSave);
                }
            }
        }

        if (minCyl > skuMinCyl)
        {
            for (int sph = skuMinSph; sph <= skuMaxSph; sph += 25)
            {
                for (int cyl = skuMinCyl; cyl < minCyl; cyl += 25)
                {
                    RemoveByKey(existing, spu.Code, sph, cyl, toSave);
                }
            }
        }

        if (maxCyl < skuMaxCyl)
        {
            for (int sph = skuMinSph; sph <= skuMaxSph; sph += 25)
            {
                for (int cyl = skuMaxCyl; cyl > maxCyl; cyl -= 25)
                {
                    RemoveByKey(existing, spu.Code, sph, cyl, toSave);
                }
            }
        }
    }

    /// <summary>
    /// 按SPH/CYL找到对应SKU, 标记删除并加入待持久化列表
    /// </summary>
    /// <param name="existing">已有SKU列表</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="sph">球镜度</param>
    /// <param name="cyl">柱镜度</param>
    /// <param name="toSave">待持久化列表</param>
    private static void RemoveByKey(List<Sku> existing, string spuCode, int sph, int cyl, List<Sku> toSave)
    {
        SpecAttributeVO specAttributes = SpecAttributeVO.CreateEndProduct(sph, cyl);
        string signature = Sku.CalculateSignature(spuCode, specAttributes);
        Sku? model = existing.FirstOrDefault(x => signature == x.AttributesSignature);
        if (model != null)
        {
            model.Delete();
            toSave.Add(model);
        }
    }

    /// <summary>
    /// 读取Spu属性里的整数值, 缺失时抛异常
    /// </summary>
    /// <param name="spu">产品</param>
    /// <param name="key">属性键</param>
    /// <returns>属性整数值</returns>
    private static int GetIntAttr(Spu spu, string key)
    {
        object? value = spu.Attributes == null ? null : spu.Attributes.TryGetValue(key, out object? v) ? v : null;
        if (value == null)
        {
            throw new UserFriendlyException($"产品属性[{key}]不存在!");
        }

        return int.Parse(value.ToString()!);
    }

}
