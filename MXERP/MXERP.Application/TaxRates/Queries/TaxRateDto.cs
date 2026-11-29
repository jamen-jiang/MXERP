using Snow.Application.Dtos;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 税率响应: 与 Java 侧 TaxRateResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// </summary>
public sealed class TaxRateDto : AuditedEntityDto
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
    /// 税率值
    /// </summary>
    public decimal Rate { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
