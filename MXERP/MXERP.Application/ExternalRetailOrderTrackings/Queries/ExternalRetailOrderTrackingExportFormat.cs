using MXERP.Application.Common.Excel;
using Snow.Excel;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 最新时间外部散镜订单跟踪导出列模型
/// </summary>
/// <remarks>
/// C# 的 IExcelAccessor 只导出带 [ExcelColumn] 的属性(Java 侧是全部字段),
/// 所以这里每个要导出的列都必须标注。
/// </remarks>
public sealed class ExternalRetailOrderTrackingExportFormat
{
    /// <summary>
    /// 外部散镜订单号
    /// </summary>
    [ExcelColumn("外部散镜订单号")]
    public string ExternalRetailOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 出部门
    /// </summary>
    [ExcelColumn("出部门")]
    public string OutDepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 入部门
    /// </summary>
    [ExcelColumn("入部门")]
    public string InDepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 工序
    /// </summary>
    [ExcelColumn("工序")]
    public string WorkStepName { get; set; } = string.Empty;

    /// <summary>
    /// 原因
    /// </summary>
    [ExcelColumn("原因")]
    public string? Reason { get; set; }

    /// <summary>
    /// 员工
    /// </summary>
    [ExcelColumn("员工")]
    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    [ExcelColumn("创建时间")]
    public DateTime CreationTime { get; set; }
}
