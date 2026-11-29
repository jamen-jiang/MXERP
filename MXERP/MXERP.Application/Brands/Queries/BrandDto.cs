using Snow.Application.Dtos;

namespace MXERP.Application.Brands.Queries;

/// <summary>
/// 品牌响应: 与 Java 侧 BrandResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// </summary>
public sealed class BrandDto : AuditedEntityDto
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
