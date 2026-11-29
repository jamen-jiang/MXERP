using Snow.Application.Dtos;

namespace MXERP.Application.I18n.Queries;

/// <summary>
/// 国际化响应(对应 Java 的 I18nResponse)
/// </summary>
public sealed class I18nDto : EntityDto
{
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 关联Id
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 语言
    /// </summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// 值
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
