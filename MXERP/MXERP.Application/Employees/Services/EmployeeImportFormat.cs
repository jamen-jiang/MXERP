using Snow.Excel;

namespace MXERP.Application.Employees.Services;

/// <summary>
/// 员工导入格式: 列序与 Java 侧 EmployeeImportFormat 一致(模板列序即属性声明顺序)
/// </summary>
public sealed class EmployeeImportFormat
{
    /// <summary>
    /// 员工号
    /// </summary>
    [ExcelColumn("员工号", Required = true)]
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 员工条码
    /// </summary>
    [ExcelColumn("员工条码", Required = true)]
    public string BarCode { get; set; } = string.Empty;

    /// <summary>
    /// 员工姓名
    /// </summary>
    [ExcelColumn("员工姓名", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 所属部门
    /// </summary>
    [ExcelColumn("所属部门", Required = true)]
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 性别(男,女)
    /// </summary>
    [ExcelColumn("性别")]
    public string? Gender { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    [ExcelColumn("是否启用")]
    public bool? IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelColumn("备注")]
    public string? Remark { get; set; }
}
