using MXERP.Common.Excel;

namespace MXERP.Application.Diameters.Services;

/// <summary>
/// 直径导入行: 对应 Java 侧 DiameterImportFormat
/// </summary>
/// <remarks>
/// 表头占 2 行(标题 + 列名), 数据从第 3 行开始, 与 Excel 模版一致。
/// </remarks>
public sealed class DiameterImportFormat
{
    /// <summary>
    /// 直径大小
    /// </summary>
    [ExcelProperty("直径")]
    public int Size { get; set; }

    /// <summary>
    /// 颜色
    /// </summary>
    [ExcelProperty("颜色")]
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
