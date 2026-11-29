namespace MXERP.Common.Excel;

/// <summary>
/// 标记属性不参与 Excel 列模型: 导出不生成列, 导入也不回填(对应 Java 的 @ExcelIgnore)
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ExcelIgnoreAttribute : Attribute
{
}
