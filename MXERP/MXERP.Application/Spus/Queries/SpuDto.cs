using MXERP.Application.Companies.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.Spus.Queries;

/// <summary>
/// 产品响应: 与 Java 侧 SpuResponse 字段一致
/// <para>关联字段(供应商/品牌/币种/单位/税率)不在聚合上, 由查询服务左连接后填进来。</para>
/// <para>附件Id与公司列表由查询服务按主表Id批量回填, 对应 Java MyBatis 的嵌套 select。</para>
/// </summary>
public sealed class SpuDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 组别
    /// </summary>
    public string? Group { get; set; }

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
    /// 供应商编号
    /// </summary>
    public string? SupplierNumber { get; set; }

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
    /// 产品代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    public decimal PurchasePrice { get; set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 币种名称
    /// </summary>
    public string CurrencyName { get; set; } = string.Empty;

    /// <summary>
    /// 单位Id
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    public string UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 单位名称
    /// </summary>
    public string UnitName { get; set; } = string.Empty;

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
    /// 是否停订
    /// </summary>
    public bool IsDisabled { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; set; }

    /// <summary>
    /// 附件Id列表
    /// </summary>
    public List<long> AttachmentIds { get; set; } = new List<long>();

    /// <summary>
    /// 公司列表
    /// </summary>
    public List<CompanyDto> Companies { get; set; } = new List<CompanyDto>();

    /// <summary>
    /// 公司Id列表(对应 Java SpuResponse 的计算属性 getCompanyIds)
    /// </summary>
    public List<long> CompanyIds => Companies.Select(x => x.Id).ToList();
}
