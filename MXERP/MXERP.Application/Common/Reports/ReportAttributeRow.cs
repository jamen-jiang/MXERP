namespace MXERP.Application.Common.Reports;

/// <summary>
/// 报表属性行: 模板里 SpuAttributes 数据源的 Key/Value 两列
/// </summary>
public sealed class ReportAttributeRow
{
    /// <summary>
    /// 属性代码
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// 属性值
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
