namespace MXERP.Application.Dictionaries.Commands;

/// <summary>
/// 字典项载荷(对应 Java 的 DictionaryItemPayload)
/// </summary>
/// <param name="Value">字典值</param>
/// <param name="Label">字典标签</param>
/// <param name="Sort">排序</param>
/// <param name="Remark">备注</param>
public sealed record DictionaryItemPayload(string Value, string Label, int? Sort, string? Remark);
