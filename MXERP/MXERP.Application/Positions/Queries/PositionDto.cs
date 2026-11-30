using Snow.Application.Dtos;

namespace MXERP.Application.Positions.Queries;

/// <summary>
/// 仓位响应: 与 Java 侧 PositionResponse 字段一致
/// </summary>
/// <remarks>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</remarks>
public sealed class PositionDto : AuditedEntityDto
{
    /// <summary>
    /// 分类
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// 仓位代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 仓位名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 仓位简称
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 成品代码
    /// </summary>
    public string? EndProductCode { get; set; }

    /// <summary>
    /// 半成品代码
    /// </summary>
    public string? SemiProductCode { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
