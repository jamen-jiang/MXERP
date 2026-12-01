using Snow.Application.Dtos;

namespace MXERP.Application.Skus.Queries;

/// <summary>
/// SKU响应
/// </summary>
public sealed class SkuDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long? BrandId { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long? CurrencyId { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 币种名称
    /// </summary>
    public string? CurrencyName { get; set; }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long? UnitId { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    public string? UnitCode { get; set; }

    /// <summary>
    /// 单位名称
    /// </summary>
    public string? UnitName { get; set; }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long? TaxRateId { get; set; }

    /// <summary>
    /// 税率代码
    /// </summary>
    public string? TaxRateCode { get; set; }

    /// <summary>
    /// 税率名称
    /// </summary>
    public string? TaxRateName { get; set; }

    /// <summary>
    /// 起订量
    /// </summary>
    public decimal? Moq { get; set; }

    /// <summary>
    /// 是否禁用
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// 产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }

    /// <summary>
    /// 关键属性值
    /// </summary>
    public SortedDictionary<string, object?>? KeyAttributes { get; set; }

    /// <summary>
    /// 非关键属性值
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 属性值(关键属性 + 非关键属性合并, 对应 Java 侧 getAttributes())
    /// </summary>
    public SortedDictionary<string, object?> Attributes
    {
        get
        {
            SortedDictionary<string, object?> merged = new(StringComparer.Ordinal);
            if (KeyAttributes is not null)
            {
                foreach (KeyValuePair<string, object?> pair in KeyAttributes)
                {
                    merged[pair.Key] = pair.Value;
                }
            }

            if (OtherAttributes is not null)
            {
                foreach (KeyValuePair<string, object?> pair in OtherAttributes)
                {
                    merged[pair.Key] = pair.Value;
                }
            }

            return merged;
        }
    }
}
