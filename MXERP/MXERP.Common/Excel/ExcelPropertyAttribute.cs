namespace MXERP.Common.Excel;

/// <summary>
/// 声明一个 Excel 列: 与 Java 侧 @ExcelProperty 等价
/// <para>表头标题取 <see cref="Title"/>, 为空则取属性名; 列名(双行表头第二行 / 导入定位用)取 <see cref="Name"/>, 为空则由属性名推导成驼峰。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ExcelPropertyAttribute : Attribute
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="title">表头标题, 为空则取属性名</param>
    public ExcelPropertyAttribute(string? title = null)
    {
        Title = title;
    }

    /// <summary>
    /// 表头标题
    /// </summary>
    public string? Title { get; }

    /// <summary>
    /// 列名: 双行表头的第二行, 也是导入时定位列的依据
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 是否必填(仅影响模板表头标红)
    /// </summary>
    public bool Required { get; set; }
}
