using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.SalesSpus;

namespace MXERP.Domain.SalesSkus;

/// <summary>
/// 销售SKU领域服务
/// </summary>
[ScopedService]
public class SalesSkuDomainService
{
    private readonly ISalesSkuRepository _salesSkuRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    public SalesSkuDomainService(ISalesSkuRepository salesSkuRepository, ISalesSpuRepository salesSpuRepository)
    {
        _salesSkuRepository = salesSkuRepository;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <summary>
    /// 创建销售SKU(入参为Id, 不解析Code)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    public async Task<SalesSku> CreateAsync(string productType, long salesSpuId, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        return await BuildSalesSkuAsync(productType, salesSpuId, opc, specAttributes, otherAttributes, cancellationToken);
    }

    /// <summary>
    /// 导入生成(存在则修改, 不存在则新建)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    public async Task<SalesSku> ImportGenerateAsync(string productType, long salesSpuId, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId, cancellationToken);
        if (salesSpu == null)
        {
            throw new UserFriendlyException($"销售产品{salesSpuId}不存在!");
        }

        string signature = SalesSku.CalculateSignature(salesSpu.Code, specAttributes);
        SalesSku? model = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
        if (model == null)
        {
            model = await BuildSalesSkuAsync(productType, salesSpuId, opc, specAttributes, otherAttributes, cancellationToken);
        }
        else
        {
            await ModifyAsync(model, opc, otherAttributes, cancellationToken);
        }

        return model;
    }

    /// <summary>
    /// 修改(按Id查询后修改)
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    public async Task<SalesSku> ModifyAsync(long id, string? opc, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default)
    {
        SalesSku? model = await _salesSkuRepository.FindAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("产品Sku不存在!");
        }

        await ModifyAsync(model, opc, otherAttributes, cancellationToken);
        return model;
    }

    /// <summary>
    /// 从销售产品生成销售SKU(按产品类型分流)
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>需要持久化的聚合列表(含新增 + 已标记删除的)</returns>
    public async Task<List<SalesSku>> CreateFromSalesSpuAsync(long salesSpuId, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId, cancellationToken);
        if (salesSpu == null)
        {
            throw new UserFriendlyException($"销售产品{salesSpuId}不存在!");
        }

        List<SalesSku> existing = await _salesSkuRepository.GetBySalesSpuIdAsync(salesSpu.Id, cancellationToken);
        var toSave = new List<SalesSku>();

        if (nameof(ProductTypeEnum.Accessory) == salesSpu.ProductType)
        {
            await CreateForAccessoryAsync(salesSpu, existing, toSave, cancellationToken);
        }
        else if (nameof(ProductTypeEnum.EndProduct) == salesSpu.ProductType)
        {
            await CreateForEndProductAsync(salesSpu, existing, toSave, cancellationToken);
        }

        return toSave;
    }

    /// <summary>
    /// 构建销售SKU(含销售产品存在性、OPC唯一性、属性组合唯一性校验)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性(已拆分)</param>
    /// <param name="otherAttributes">非关键属性(已拆分)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU</returns>
    private async Task<SalesSku> BuildSalesSkuAsync(string productType, long salesSpuId, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken)
    {
        SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId, cancellationToken);
        if (salesSpu == null)
        {
            throw new UserFriendlyException($"销售产品{salesSpuId}不存在!");
        }

        if (!opc.IsNullOrWhiteSpace() && await _salesSkuRepository.IsExistByCustomerGroupIdAndOpcExcludeIdAsync(salesSpu.CustomerGroupId, opc, null, cancellationToken))
        {
            throw new UserFriendlyException($"OPC:{opc}已存在!");
        }

        var model = new SalesSku(productType, salesSpu.CustomerGroupId, salesSpuId, salesSpu.Code, opc, specAttributes, otherAttributes);

        if (await _salesSkuRepository.IsExistByAttributesSignatureAsync(model.AttributesSignature, cancellationToken))
        {
            throw new UserFriendlyException("相同属性组合的SalesSku已存在!");
        }

        return model;
    }

    /// <summary>
    /// 修改(使用已有聚合)
    /// </summary>
    /// <param name="model">销售SKU聚合</param>
    /// <param name="opc">Opc</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ModifyAsync(SalesSku model, string? opc, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken)
    {
        if (!opc.IsNullOrWhiteSpace() && await _salesSkuRepository.IsExistByCustomerGroupIdAndOpcExcludeIdAsync(model.CustomerGroupId, opc, model.Id, cancellationToken))
        {
            throw new UserFriendlyException($"OPC:{opc}已存在!");
        }

        model.Modify(opc, otherAttributes);
    }

    /// <summary>
    /// 辅料: 生成一个无关键属性的销售SKU(如已存在则跳过)
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="existing">已有销售SKU列表</param>
    /// <param name="toSave">待持久化列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task CreateForAccessoryAsync(SalesSpu salesSpu, List<SalesSku> existing, List<SalesSku> toSave, CancellationToken cancellationToken)
    {
        string signature = SalesSku.CalculateSignature(salesSpu.Code, null);
        bool exists = existing.Any(x => signature == x.AttributesSignature);
        if (!exists)
        {
            SalesSku model = await BuildSalesSkuAsync(salesSpu.ProductType, salesSpu.Id, null, null, null, cancellationToken);
            toSave.Add(model);
        }
    }

    /// <summary>
    /// 成品: 按SPH/CYL组合生成, 超出区间的旧销售SKU标记删除
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="existing">已有销售SKU列表</param>
    /// <param name="toSave">待持久化列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task CreateForEndProductAsync(SalesSpu salesSpu, List<SalesSku> existing, List<SalesSku> toSave, CancellationToken cancellationToken)
    {
        int minSph = GetIntAttr(salesSpu, "MinSPH");
        int maxSph = GetIntAttr(salesSpu, "MaxSPH");
        int minCyl = GetIntAttr(salesSpu, "MinCYL");
        int maxCyl = GetIntAttr(salesSpu, "MaxCYL");

        for (int sph = minSph; sph <= maxSph; sph += 25)
        {
            for (int cyl = minCyl; cyl <= maxCyl; cyl += 25)
            {
                SpecAttributeVO specAttributes = SpecAttributeVO.CreateEndProduct(sph, cyl);
                string signature = SalesSku.CalculateSignature(salesSpu.Code, specAttributes);
                bool exists = existing.Any(x => signature == x.AttributesSignature);
                if (!exists)
                {
                    SalesSku model = await BuildSalesSkuAsync(salesSpu.ProductType, salesSpu.Id, null, specAttributes, null, cancellationToken);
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
                    RemoveByKey(existing, salesSpu.Code, sph, cyl, toSave);
                }
            }
        }

        if (maxSph < skuMaxSph)
        {
            for (int sph = skuMaxSph; sph > maxSph; sph -= 25)
            {
                for (int cyl = skuMinCyl; cyl <= skuMaxCyl; cyl += 25)
                {
                    RemoveByKey(existing, salesSpu.Code, sph, cyl, toSave);
                }
            }
        }

        if (minCyl > skuMinCyl)
        {
            for (int sph = skuMinSph; sph <= skuMaxSph; sph += 25)
            {
                for (int cyl = skuMinCyl; cyl < minCyl; cyl += 25)
                {
                    RemoveByKey(existing, salesSpu.Code, sph, cyl, toSave);
                }
            }
        }

        if (maxCyl < skuMaxCyl)
        {
            for (int sph = skuMinSph; sph <= skuMaxSph; sph += 25)
            {
                for (int cyl = skuMaxCyl; cyl > maxCyl; cyl -= 25)
                {
                    RemoveByKey(existing, salesSpu.Code, sph, cyl, toSave);
                }
            }
        }
    }

    /// <summary>
    /// 按SPH/CYL找到对应销售SKU, 标记删除并加入待持久化列表
    /// </summary>
    /// <param name="existing">已有销售SKU列表</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="sph">球镜度</param>
    /// <param name="cyl">柱镜度</param>
    /// <param name="toSave">待持久化列表</param>
    private static void RemoveByKey(List<SalesSku> existing, string salesSpuCode, int sph, int cyl, List<SalesSku> toSave)
    {
        SpecAttributeVO specAttributes = SpecAttributeVO.CreateEndProduct(sph, cyl);
        string signature = SalesSku.CalculateSignature(salesSpuCode, specAttributes);
        SalesSku? model = existing.FirstOrDefault(x => signature == x.AttributesSignature);
        if (model != null)
        {
            model.Delete();
            toSave.Add(model);
        }
    }

    /// <summary>
    /// 读取销售产品属性里的整数值, 缺失时抛异常
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="key">属性键</param>
    /// <returns>属性整数值</returns>
    private static int GetIntAttr(SalesSpu salesSpu, string key)
    {
        object? value = salesSpu.Attributes == null ? null : salesSpu.Attributes.TryGetValue(key, out object? v) ? v : null;
        if (value == null)
        {
            throw new UserFriendlyException($"销售产品属性[{key}]不存在!");
        }

        return int.Parse(value.ToString()!);
    }

}
