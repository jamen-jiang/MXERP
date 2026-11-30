using MXERP.Application.Posts.Queries;
using MXERP.Application.Roles.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.Users.Queries;

/// <summary>
/// 用户响应: 与 Java 侧 UserResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// <para>岗位与角色不是聚合上的标量字段, 由查询服务在主表取出后按 UserId 批量回填, 避免 N+1。</para>
/// </summary>
public sealed class UserDto : AuditedEntityDto
{
    /// <summary>
    /// 用户名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 账号
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 密码: 与 Java 侧 UserResponse 保持一致, 详情接口会带出
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 角色列表
    /// </summary>
    public List<RoleDto> Roles { get; set; } = [];

    /// <summary>
    /// 岗位列表
    /// </summary>
    public List<PostDto> Posts { get; set; } = [];

    /// <summary>
    /// 岗位所属公司Id集合(对应 Java 侧 UserResponse.getCompanyIds)
    /// </summary>
    public List<long> CompanyIds => Posts.Select(x => x.CompanyId).Distinct().ToList();

    /// <summary>
    /// 岗位所属部门Id集合(对应 Java 侧 UserResponse.getDepartmentIds)
    /// </summary>
    public List<long> DepartmentIds => Posts.Select(x => x.DepartmentId).Distinct().ToList();

    /// <summary>
    /// 岗位Id集合(对应 Java 侧 UserResponse.getPostIds)
    /// </summary>
    public List<long> PostIds => Posts.Select(x => x.Id).ToList();

    /// <summary>
    /// 角色Id集合(对应 Java 侧 UserResponse.getRoleIds)
    /// </summary>
    public List<long> RoleIds => Roles.Select(x => x.Id).ToList();
}
