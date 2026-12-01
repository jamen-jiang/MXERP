using CurrencyEntity = MXERP.Domain.Currencies.Currency;
using SpuBrandEntity = MXERP.Domain.SpuBrands.SpuBrand;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using TaxRateEntity = MXERP.Domain.TaxRates.TaxRate;
using UnitEntity = MXERP.Domain.Units.Unit;

namespace MXERP.Infrastructure.Spus;

/// <summary>
/// 产品查询中间形状: 主表 + 五个 N:1 关联
/// <para>对应 Java 侧 SpuQueryMapper.xml 的 Columns + From(Supplier / SpuBrand / Currency / Unit / TaxRate 全部 LEFT JOIN)。</para>
/// <para>属性名与实体类型重名, 这里统一用 *Entity 别名区分。</para>
/// </summary>
public sealed class SpuJoinShape
{
    /// <summary>
    /// 产品主表
    /// </summary>
    public SpuEntity Spu { get; set; } = null!;

    /// <summary>
    /// 供应商
    /// </summary>
    public SupplierEntity? Supplier { get; set; }

    /// <summary>
    /// 产品品牌
    /// </summary>
    public SpuBrandEntity? SpuBrand { get; set; }

    /// <summary>
    /// 币种
    /// </summary>
    public CurrencyEntity? Currency { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public UnitEntity? Unit { get; set; }

    /// <summary>
    /// 税率
    /// </summary>
    public TaxRateEntity? TaxRate { get; set; }
}
