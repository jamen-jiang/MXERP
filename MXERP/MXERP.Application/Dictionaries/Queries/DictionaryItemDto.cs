using Snow.Application.Dtos;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 字典项响应(对应 Java 的 DictionaryItemResponse)
/// </summary>
/// <remarks>
/// Java 侧还有 i18ns(国际化列表)但已被注释掉, 本轮不迁 i18n 模块, 故不带。
/// </remarks>
public sealed class DictionaryItemDto : EntityDto
{
    /// <summary>
    /// 字典Id
    /// </summary>
    public long? DictionaryId { get; set; }

    /// <summary>
    /// 字典值
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// 字典标签
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}
