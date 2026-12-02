using System.ComponentModel.DataAnnotations;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;

namespace MXERP.Application.SalesSkus.Services;

/// <summary>
/// 销售SKU 导入格式(对应 Java 侧 SalesSkuImportFormat)
/// <para>固定列按 ExcelProperty 绑定; 属性列(列名 = 属性 Code)由 IExcelAccessor 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SalesSkuImportFormat : IExcelAttributeRow
{
    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelProperty("公司代码")]
    [Required]
    public string? CompanyCode { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelProperty("销售产品代码")]
    [Required]
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// OPC
    /// </summary>
    [ExcelProperty("OPC")]
    public string? Opc { get; set; }


    /// <inheritdoc />
    public Dictionary<string, object?> Attributes { get; } = [];
}
