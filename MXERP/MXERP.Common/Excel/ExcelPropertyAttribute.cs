namespace MXERP.Common.Excel;

/// <summary>
/// 声明一个 Excel 列: 与 Java 侧 @ExcelProperty 等价
/// <para>表头名称取 <see cref="Name"/>, 为空则取属性名; 导入同样按表头名称绑定。
/// 是否必填由属性上的 <see cref="System.ComponentModel.DataAnnotations.RequiredAttribute"/> 决定。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ExcelPropertyAttribute : Attribute
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="name">表头名称, 为空则取属性名</param>
    public ExcelPropertyAttribute(string? name = null)
    {
        Name = name;
    }

    /// <summary>
    /// 表头名称
    /// </summary>
    public string? Name { get; }
}
