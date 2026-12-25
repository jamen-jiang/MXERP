namespace MXERP.Application.SpecAttributes.Commands;

/// <summary>
/// 属性校验规则载荷(对应 Java 的 SpecAttributeValidateRulePayload)
/// </summary>
/// <param name="Expression">表达式</param>
/// <param name="ErrorMessage">错误提示</param>
/// <param name="Sort">排序</param>
public sealed record SpecAttributeValidateRulePayload(string Expression, string ErrorMessage, int? Sort);
