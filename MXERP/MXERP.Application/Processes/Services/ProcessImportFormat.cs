using MXERP.Common.Excel;

namespace MXERP.Application.Processes.Services;

/// <summary>
/// 工序导入格式: 列序与 Java 侧 ProcessImportFormat 一致
/// </summary>
public sealed class ProcessImportFormat
{
    /// <summary>
    /// 工序类型
    /// </summary>
    [ExcelProperty("工序类型", Required = true)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 工序代码
    /// </summary>
    [ExcelProperty("工序代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称
    /// </summary>
    [ExcelProperty("工序名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    [ExcelProperty("价格", Required = true)]
    public decimal Price { get; set; }

    /// <summary>
    /// 成本
    /// </summary>
    [ExcelProperty("成本", Required = true)]
    public decimal Cost { get; set; }

    /// <summary>
    /// 车房可用
    /// </summary>
    [ExcelProperty("车房可用", Required = true)]
    public bool IsCFUsable { get; set; }

    /// <summary>
    /// 库存可用
    /// </summary>
    [ExcelProperty("库存可用", Required = true)]
    public bool IsKCUsable { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
