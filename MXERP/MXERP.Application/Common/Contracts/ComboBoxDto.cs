namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 下拉框响应(对应 Java 的 ComboBoxResponse)
/// </summary>
public sealed class ComboBoxDto
{
    /// <summary>
    /// 分类(字典类型)
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 下拉框项列表
    /// </summary>
    public List<ComboBoxItemDto> ComboBoxItems { get; set; } = [];
}
