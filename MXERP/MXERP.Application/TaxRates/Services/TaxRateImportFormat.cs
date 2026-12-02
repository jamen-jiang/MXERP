using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.TaxRates.Services;

/// <summary>
/// 税率导入格式: 列与「添加税率」表单一致(代码/名称/税率值/排序/备注)
/// </summary>
public sealed class TaxRateImportFormat
{
    /// <summary>
    /// 代码
    /// </summary>
    [ExcelProperty("代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    [ExcelProperty("名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 税率值
    /// </summary>
    [ExcelProperty("税率值")]
    [Required]
    public decimal Rate { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    [ExcelProperty("排序")]
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
