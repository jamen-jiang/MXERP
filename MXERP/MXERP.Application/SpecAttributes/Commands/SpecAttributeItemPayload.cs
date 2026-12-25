namespace MXERP.Application.SpecAttributes.Commands;

/// <summary>
/// 属性项载荷(对应 Java 的 SpecAttributeItemPayload)
/// </summary>
/// <param name="Value">属性值</param>
/// <param name="Name">属性值名称</param>
/// <param name="IsDefault">是否默认</param>
/// <param name="Sort">排序</param>
/// <remarks>IsDefault 用 bool 而不是 bool?: System.Text.Json 要求构造器参数类型与属性类型一致,
/// 缺字段自然为 false, 与 Java 紧凑构造器里的 requireNonNullElse(isDefault, false) 等价。</remarks>
public sealed record SpecAttributeItemPayload(string Value, string Name, bool IsDefault, int? Sort);
