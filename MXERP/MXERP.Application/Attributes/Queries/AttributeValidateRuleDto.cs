using Snow.Application.Dtos;

namespace MXERP.Application.Attributes.Queries;

/// <summary>
/// 属性校验规则响应(对应 Java 的 AttributeValidateRuleResponse)
/// </summary>
public sealed class AttributeValidateRuleDto : EntityDto
{
    /// <summary>
    /// 属性Id
    /// </summary>
    public long? AttributeId { get; set; }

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
