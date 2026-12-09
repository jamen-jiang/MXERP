using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 最新时间外部散镜订单跟踪导出列模型
/// </summary>
/// <remarks>
/// C# 的 IExcelAccessor 只导出带 [ExcelProperty] 的属性(Java 侧是全部字段),
/// 所以这里每个要导出的列都必须标注。
/// </remarks>
public sealed class ExternalRetailOrderTrackingExportFormat
{
    /// <summary>
    /// 外部散镜订单号
    /// </summary>
    [ExcelProperty("外部散镜订单号")]
    public string ExternalRetailOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 出部门
    /// </summary>
    [ExcelProperty("出部门")]
    public string OutDepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 入部门
    /// </summary>
    [ExcelProperty("入部门")]
    public string InDepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 工序
    /// </summary>
    [ExcelProperty("工序")]
    public string WorkStepName { get; set; } = string.Empty;

    /// <summary>
    /// 原因
    /// </summary>
    [ExcelProperty("原因")]
    public string? Reason { get; set; }

    /// <summary>
    /// 员工
    /// </summary>
    [ExcelProperty("员工")]
    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    [ExcelProperty("创建时间")]
    public DateTime CreationTime { get; set; }
}
