using System.ComponentModel.DataAnnotations;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;

namespace MXERP.Application.Skus.Services;

/// <summary>
/// SKU 导入格式(对应 Java 侧 SkuImportFormat)
/// <para>固定列按 ExcelProperty 绑定; 属性列(列名 = 属性 Code)由 IExcelAccessor 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SkuImportFormat : IExcelAttributeRow
{
    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码")]
    [Required]
    public string? SpuCode { get; set; }

    /// <summary>
    /// OPC
    /// </summary>
    [ExcelProperty("OPC")]
    public string? Opc { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    [ExcelProperty("采购价格")]
    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelProperty("币种代码")]
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 单位代码
    /// </summary>
    [ExcelProperty("单位代码")]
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


    /// <inheritdoc />
    public Dictionary<string, object?> Attributes { get; } = [];
}
