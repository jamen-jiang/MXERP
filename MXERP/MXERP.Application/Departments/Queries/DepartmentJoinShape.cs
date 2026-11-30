using MXERP.Domain.Companies;
using MXERP.Domain.Departments;

namespace MXERP.Application.Departments.Queries;

/// <summary>
/// 「部门左连接公司、再左连接父部门」的中间形状
/// <para>EF Core 先把两次连接的结果投影成这个具名类型, 再由 DepartmentMappingProfile 摊平成 <see cref="DepartmentDto"/>。</para>
/// </summary>
public sealed class DepartmentJoinShape
{
    /// <summary>
    /// 部门
    /// </summary>
    public Department Department { get; set; } = null!;

    /// <summary>
    /// 公司: 公司被删或不存在时为空
    /// </summary>
    public Company? Company { get; set; }

    /// <summary>
    /// 父部门: 顶级部门为空
    /// </summary>
    public Department? Parent { get; set; }
}
