using Snow.Application.Dtos;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 字典响应(对应 Java 的 DictionaryResponse)
/// </summary>
public sealed class DictionaryDto : AuditedEntityDto
{
    /// <summary>
    /// 字典类型
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 字典类型名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 字典项列表
    /// </summary>
    public List<DictionaryItemDto> DictionaryItems { get; set; } = [];
}
