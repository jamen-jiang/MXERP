using System.ComponentModel.DataAnnotations;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;

namespace MXERP.Application.Spus.Services;

/// <summary>
/// 产品导入格式(对应 Java 侧 SpuImportFormat)
/// <para>固定列按 ExcelProperty 绑定; 属性列(列名 = 属性 Code)由 IExcelAccessor 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SpuImportFormat : IExcelAttributeRow
{
    /// <summary>
    /// 组别
    /// </summary>
    [ExcelProperty("组别")]
    public string? Group { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    [ExcelProperty("供应商代码")]
    [Required]
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelProperty("品牌代码")]
    public string? BrandCode { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码")]
    [Required]
    public string? Code { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    [ExcelProperty("产品名称")]
    [Required]
    public string? Name { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    [ExcelProperty("产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    [ExcelProperty("采购价格")]
    [Required]
    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelProperty("币种代码")]
    [Required]
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    [ExcelProperty("单位代码")]
    [Required]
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


    /// <inheritdoc />
    /// <summary>
    /// 公司代码(逗号分隔)
    /// </summary>
    [ExcelProperty("公司代码")]
    public string? CompanyCodes { get; set; }

    /// <inheritdoc />
    public Dictionary<string, object?> Attributes { get; } = [];
}
