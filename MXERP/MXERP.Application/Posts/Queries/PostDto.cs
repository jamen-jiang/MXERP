using MXERP.Application.Roles.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 岗位响应: 与 Java 侧 PostResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// <para>公司/部门/职级不在聚合上, 由查询服务 JOIN 后填进来; 角色列表在分页取出主表后批量回填。</para>
/// </summary>
public sealed class PostDto : AuditedEntityDto
{
    /// <summary>
    /// 岗位名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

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
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }

    /// <summary>
    /// 部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 职级Id
    /// </summary>
    public long RankId { get; set; }

    /// <summary>
    /// 职级名称
    /// </summary>
    public string RankName { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 角色列表
    /// </summary>
    public List<RoleDto> Roles { get; set; } = [];
    public List<long> RoleIds
    {
        get { return Roles.Select(s => s.Id).ToList(); }
    }
}
