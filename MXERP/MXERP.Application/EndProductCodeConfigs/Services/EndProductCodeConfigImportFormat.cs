using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.EndProductCodeConfigs.Services;

/// <summary>
/// 成品代码配置导入格式: 与 Java 侧 EndProductCodeConfigImportFormat 字段一致(顺序也一致, 模板列序由它决定)
/// </summary>
public sealed class EndProductCodeConfigImportFormat
{
    /// <summary>
    /// 分类(Total / Inactive)
    /// </summary>
    [ExcelProperty("分类")]
    [Required]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 成品代码
    /// </summary>
    [ExcelProperty("成品代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 度数类型(+/- 或 -/-)
    /// </summary>
    [ExcelProperty("度数类型")]
    [Required]
    public string DegreesType { get; set; } = string.Empty;

    /// <summary>
    /// 排序(可空)
    /// </summary>
    [ExcelProperty("排序")]
    public int? Sort { get; set; }
}
