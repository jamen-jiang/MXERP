using MXERP.Common.Excel;

namespace MXERP.Application.Spus.Services;

/// <summary>
/// 产品导入格式(固定列部分): 对应 Java 侧 SpuImportFormat
/// <para>属性列与公司代码列在 C# 侧由 <see cref="SpuService"/> 直接按原始行读取, 不放进本类型,
/// 因为属性列随产品类型动态变化, 无法用固定特性描述。</para>
/// </summary>
public sealed class SpuImportFormat
{
    /// <summary>
    /// 组别
    /// </summary>
    [ExcelProperty("组别")]
    public string? Group { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    [ExcelProperty("供应商代码", Required = true)]
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelProperty("品牌代码")]
    public string? BrandCode { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码", Required = true)]
    public string? Code { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    [ExcelProperty("产品名称", Required = true)]
    public string? Name { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    [ExcelProperty("产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    [ExcelProperty("采购价格", Required = true)]
    public decimal PurchasePrice { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelProperty("币种代码", Required = true)]
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    [ExcelProperty("单位代码", Required = true)]
    public string? UnitCode { get; set; }

    /// <summary>
    /// 税率代码
    /// </summary>
    [ExcelProperty("税率代码")]
    public string? TaxRateCode { get; set; }

    /// <summary>
    /// 起订量
    /// </summary>
    [ExcelProperty("起订量")]
    public decimal? Moq { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
