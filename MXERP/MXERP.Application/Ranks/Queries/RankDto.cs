using Snow.Application.Dtos;

namespace MXERP.Application.Ranks.Queries;

/// <summary>
/// 职级响应: 与 Java 侧 RankResponse 字段一致
/// </summary>
/// <remarks>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</remarks>
public sealed class RankDto : AuditedEntityDto
{
    /// <summary>
    /// 层级路径
    /// </summary>
    public string? Level { get; set; }

    /// <summary>
    /// 上级Id
    /// </summary>
    public long? ParentId { get; set; }

    /// <summary>
    /// 职级名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
