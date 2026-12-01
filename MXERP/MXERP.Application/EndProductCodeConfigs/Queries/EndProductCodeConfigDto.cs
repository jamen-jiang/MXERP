using Snow.Application.Dtos;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 成品代码配置响应: 与 Java 侧 EndProductCodeConfigResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供, 这里只声明业务字段。</para>
/// <para>Java 的 Response 里有 remark, 但 Java 实体与数据库表都没有 Remark 列(映射出来恒为 null), 这里保留字段以对齐响应形状。</para>
/// </summary>
public sealed class EndProductCodeConfigDto : AuditedEntityDto
{
    /// <summary>
    /// 分类(Total / Inactive)
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码(产品缺失时为空串, 对应 Java 的 LEFT JOIN)
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 度数类型(+/- 正散 / -/- 负散)
    /// </summary>
    public string DegreesType { get; set; } = string.Empty;

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注(可空): 与 Java 一致, 表里没有该列, 恒为 null
    /// </summary>
    public string? Remark { get; set; }
}
