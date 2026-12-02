using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.SalesSpuOtherAssignItems.Services;

/// <summary>
/// 销售产品其他分配项导入格式
/// </summary>
public sealed class SalesSpuOtherAssignItemImportFormat
{
    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelProperty("公司代码")]
    [Required]
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelProperty("销售产品代码")]
    [Required]
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 焗色
    /// </summary>
    [ExcelProperty("焗色")]
    [Required]
    public string Coating { get; set; } = string.Empty;

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelProperty("产品代码")]
    [Required]
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelProperty("仓库代码")]
    [Required]
    public string WarehouseCode { get; set; } = string.Empty;
}
