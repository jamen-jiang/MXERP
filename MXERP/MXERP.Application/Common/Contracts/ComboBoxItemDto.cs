using MXERP.Application.I18n.Queries;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 下拉框项响应(对应 Java 的 ComboBoxItemResponse)
/// </summary>
/// <remarks>
/// 与 Java 的 ComboBoxItemResponse 字段一致。
/// </remarks>
public sealed class ComboBoxItemDto
{
    /// <summary>
    /// 值
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// 标签
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// 国际化列表(可空)
    /// </summary>
    public List<I18nDto>? I18ns { get; set; }
}
