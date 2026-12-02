using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Brands.Services;

/// <summary>
/// 品牌导入格式: 与 Java 侧 BrandImportFormat 字段一致
/// </summary>
public sealed class BrandImportFormat
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelProperty("品牌代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 品牌名称
    /// </summary>
    [ExcelProperty("品牌名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
