using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Employees.Services;

/// <summary>
/// 员工导入格式: 列序与 Java 侧 EmployeeImportFormat 一致(模板列序即属性声明顺序)
/// </summary>
public sealed class EmployeeImportFormat
{
    /// <summary>
    /// 员工号
    /// </summary>
    [ExcelProperty("员工号")]
    [Required]
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 员工条码
    /// </summary>
    [ExcelProperty("员工条码")]
    [Required]
    public string BarCode { get; set; } = string.Empty;

    /// <summary>
    /// 员工姓名
    /// </summary>
    [ExcelProperty("员工姓名")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 所属部门
    /// </summary>
    [ExcelProperty("所属部门")]
    [Required]
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 性别(男,女)
    /// </summary>
    [ExcelProperty("性别")]
    public string? Gender { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    [ExcelProperty("是否启用")]
    public bool? IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
