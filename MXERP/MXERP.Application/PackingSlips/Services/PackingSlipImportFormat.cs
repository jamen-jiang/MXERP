using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.PackingSlips.Services;

/// <summary>
/// 装箱单导入模版行(对应 Java PackingSlipImportFormat)
/// </summary>
/// <remarks>
/// Java 侧只有一个客户单号字段; 其余验光数据由导入时向原始单(AS501)拉取后回填。
/// </remarks>
public sealed class PackingSlipImportFormat
{
    /// <summary>
    /// 客户单号
    /// </summary>
    [ExcelProperty("客户单号")]
    [Required]
    public string CustomerOrderNumber { get; set; } = string.Empty;
}
