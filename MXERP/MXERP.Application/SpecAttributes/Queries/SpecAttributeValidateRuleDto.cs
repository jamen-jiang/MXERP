using Snow.Application.Dtos;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 属性校验规则响应(对应 Java 的 SpecAttributeValidateRuleResponse)
/// </summary>
public sealed class SpecAttributeValidateRuleDto : EntityDto
{
    /// <summary>
    /// 属性Id
    /// </summary>
    public long? SpecAttributeId { get; set; }

    /// <summary>
    /// 表达式
    /// </summary>
    public string Expression { get; set; } = string.Empty;

    /// <summary>
    /// 错误提示
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }
}
