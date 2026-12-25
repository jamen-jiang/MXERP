using Snow.Application.Dtos;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 属性响应(对应 Java 的 SpecAttributeResponse)
/// </summary>
public sealed class SpecAttributeDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 属性代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 属性名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 输入类型
    /// </summary>
    public string InputType { get; set; } = string.Empty;

    /// <summary>
    /// 数据类型
    /// </summary>
    public string DataType { get; set; } = string.Empty;

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 属性项列表
    /// </summary>
    public List<SpecAttributeItemDto> SpecAttributeItems { get; set; } = [];

    /// <summary>
    /// 属性校验规则列表
    /// </summary>
    public List<SpecAttributeValidateRuleDto> SpecAttributeValidateRules { get; set; } = [];
}
