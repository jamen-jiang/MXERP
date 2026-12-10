using Snow.Excel;

namespace MXERP.Application.Brands.Services;

/// <summary>
/// 品牌导入格式: 与 Java 侧 BrandImportFormat 字段一致
/// </summary>
public sealed class BrandImportFormat
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelColumn("品牌代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 品牌名称
    /// </summary>
    [ExcelColumn("品牌名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelColumn("备注")]
    public string? Remark { get; set; }
}
