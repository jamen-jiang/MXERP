using Snow.Application.Dtos;

namespace MXERP.Application.Departments.Queries;

/// <summary>
/// 部门响应: 与 Java 侧 DepartmentResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// <para>companyCode/companyName/parentCode/parentName 来自关联查询(对应 Java Mapper XML 里的 LEFT JOIN Company / 自连接 Department)。</para>
/// </summary>
public sealed class DepartmentDto : AuditedEntityDto
{
    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 部门级别字符串(祖先Id用逗号连接, 可空)
    /// </summary>
    public string? Level { get; set; }

    /// <summary>
    /// 父Id(可空)
    /// </summary>
    public long? ParentId { get; set; }

    /// <summary>
    /// 父级部门代码(可空)
    /// </summary>
    public string? ParentCode { get; set; }

    /// <summary>
    /// 父级部门名称(可空)
    /// </summary>
    public string? ParentName { get; set; }

    /// <summary>
    /// 部门代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? NumberCode { get; set; }

    /// <summary>
    /// 电话号码(可空)
    /// </summary>
    public string? Telephone { get; set; }

    /// <summary>
    /// 传真(可空)
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
