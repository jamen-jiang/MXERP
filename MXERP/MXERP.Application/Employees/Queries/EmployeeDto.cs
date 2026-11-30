using Snow.Application.Dtos;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 员工响应: 与 Java 侧 EmployeeResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// <para><see cref="DepartmentCode"/>/<see cref="DepartmentName"/> 不在聚合上, 由查询服务 JOIN 部门表填进来。</para>
/// </summary>
public sealed class EmployeeDto : AuditedEntityDto
{
    /// <summary>
    /// 员工号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 员工条码
    /// </summary>
    public string BarCode { get; set; } = string.Empty;

    /// <summary>
    /// 员工姓名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }

    /// <summary>
    /// 部门代码(可空)
    /// </summary>
    public string? DepartmentCode { get; set; }

    /// <summary>
    /// 部门名称(可空)
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// 性别(true=女)
    /// </summary>
    public bool Gender { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
