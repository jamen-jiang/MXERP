using Snow.Application.Dtos;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 属性项响应(对应 Java 的 SpecAttributeItemResponse)
/// </summary>
public sealed class SpecAttributeItemDto : EntityDto
{
    /// <summary>
    /// 属性Id
    /// </summary>
    public long? SpecAttributeId { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// 属性值名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 是否默认
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }
}
