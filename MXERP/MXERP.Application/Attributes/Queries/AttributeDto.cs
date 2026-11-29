using Snow.Application.Dtos;

namespace MXERP.Application.Attributes.Queries;

/// <summary>
/// 属性响应(对应 Java 的 AttributeResponse)
/// </summary>
public sealed class AttributeDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 范围:Sku或Spu
    /// </summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>
    /// 属性代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 属性名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 是否关键属性
    /// </summary>
    public bool IsKey { get; set; }

    /// <summary>
    /// 输入类型
    /// </summary>
    public string InputType { get; set; } = string.Empty;

    /// <summary>
    /// 数据类型
    /// </summary>
    public string DataType { get; set; } = string.Empty;

    /// <summary>
    /// 是否必填
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 是否用于筛选
    /// </summary>
    public bool IsFilter { get; set; }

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
    public List<AttributeItemDto> AttributeItems { get; set; } = [];

    /// <summary>
    /// 属性校验规则列表
    /// </summary>
    public List<AttributeValidateRuleDto> AttributeValidateRules { get; set; } = [];
}
