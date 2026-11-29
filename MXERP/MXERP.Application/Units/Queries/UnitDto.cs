using Snow.Application.Dtos;

namespace MXERP.Application.Units.Queries;

/// <summary>
/// 单位响应: 与 Java 侧 UnitResponse 字段一致
/// </summary>
/// <remarks>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</remarks>
public sealed class UnitDto : AuditedEntityDto
{
    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
