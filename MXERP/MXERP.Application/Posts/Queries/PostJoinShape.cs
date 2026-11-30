using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.Ranks;
using PostEntity = MXERP.Domain.Posts.Post;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 「岗位左连接部门、部门再左连接公司、岗位再左连接职级」的中间形状
/// <para>对应 Java 侧 PostQueryMapper.xml 的 From 段: 公司是通过 <c>Department.CompanyId</c> 连进来的, 不是岗位上的字段。</para>
/// <para>EF Core 先把连接结果投影成这个具名类型, 再由 PostMappingProfile 摊平成 <see cref="PostDto"/>。</para>
/// </summary>
public sealed class PostJoinShape
{
    /// <summary>
    /// 岗位
    /// </summary>
    public PostEntity Post { get; set; } = null!;

    /// <summary>
    /// 部门: 部门被删或不存在时为空
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 公司: 部门为空或公司被删时为空
    /// </summary>
    public Company? Company { get; set; }

    /// <summary>
    /// 职级: 职级被删或不存在时为空
    /// </summary>
    public Rank? Rank { get; set; }
}
