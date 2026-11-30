using MXERP.Domain.Departments;
using MXERP.Domain.Employees;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 「员工左连接部门」的中间形状
/// <para>EF Core 先把连接结果投影成这个具名类型, 再由 EmployeeMappingProfile 摊平成 <see cref="EmployeeDto"/>。</para>
/// </summary>
public sealed class EmployeeJoinShape
{
    /// <summary>
    /// 员工
    /// </summary>
    public Employee Employee { get; set; } = null!;

    /// <summary>
    /// 部门: 部门被删或不存在时为空
    /// </summary>
    public Department? Department { get; set; }
}
