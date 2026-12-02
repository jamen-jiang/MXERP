using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Warehouses.Services;

/// <summary>
/// 仓库导入格式: 列序与 Java 侧 WarehouseImportFormat 一致
/// </summary>
public sealed class WarehouseImportFormat
{
    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelProperty("仓库代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    [ExcelProperty("仓库名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 仓库地址
    /// </summary>
    [ExcelProperty("仓库地址")]
    public string? Address { get; set; }

    /// <summary>
    /// 管理人
    /// </summary>
    [ExcelProperty("管理人")]
    public string? ManageManName { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    [ExcelProperty("联系电话")]
    public string? Telephone { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
