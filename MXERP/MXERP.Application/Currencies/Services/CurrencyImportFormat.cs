using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Currencies.Services;

/// <summary>
/// 币种导入格式: 与 Java 侧 CurrencyImportFormat 字段一致
/// </summary>
public sealed class CurrencyImportFormat
{
    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelProperty("币种代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 币种名称
    /// </summary>
    [ExcelProperty("币种名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 币种符号
    /// </summary>
    [ExcelProperty("币种符号")]
    [Required]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// 汇率
    /// </summary>
    [ExcelProperty("汇率")]
    [Required]
    public decimal AcceptRate { get; set; }

    /// <summary>
    /// 调整率
    /// </summary>
    [ExcelProperty("调整率")]
    [Required]
    public decimal AdjustRate { get; set; }

    /// <summary>
    /// 是否本位币
    /// </summary>
    [ExcelProperty("是否本位币")]
    public bool? IsStandard { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    [ExcelProperty("是否启用")]
    public bool? IsEnable { get; set; }
}
