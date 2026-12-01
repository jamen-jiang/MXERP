namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

using DepartmentEntity = MXERP.Domain.Departments.Department;
using EmployeeEntity = MXERP.Domain.Employees.Employee;
using ExternalLeaveStockOrderTrackingEntity = MXERP.Domain.ExternalLeaveStockOrders.ExternalLeaveStockOrderTracking;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

/// <summary>
/// 外部出库单跟踪联表投影(工序/员工/出部门/入部门)
/// </summary>
public sealed class ExternalLeaveStockOrderTrackingJoinShape
{
    /// <summary>
    /// 跟踪
    /// </summary>
    public ExternalLeaveStockOrderTrackingEntity Tracking { get; set; } = null!;

    /// <summary>
    /// 工序
    /// </summary>
    public WorkStepEntity? WorkStep { get; set; }

    /// <summary>
    /// 员工
    /// </summary>
    public EmployeeEntity? Employee { get; set; }

    /// <summary>
    /// 出部门
    /// </summary>
    public DepartmentEntity? OutDepartment { get; set; }

    /// <summary>
    /// 入部门
    /// </summary>
    public DepartmentEntity? InDepartment { get; set; }
}
