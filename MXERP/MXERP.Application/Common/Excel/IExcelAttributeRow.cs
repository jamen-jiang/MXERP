namespace MXERP.Application.Common.Excel;

/// <summary>
/// 带 EAV 动态属性袋的导入行
/// <para>固定列按 <see cref="Snow.Excel.ExcelColumnAttribute"/> 绑定; 属性列(列名 = 属性 Code)由 <see cref="IExcelAccessor.ReadExcelAsync{T}"/>
/// 按「产品类型 + 属性范围」展开后放进 <see cref="Attributes"/>。</para>
/// </summary>
public interface IExcelAttributeRow
{
    /// <summary>
    /// 动态属性值: 键为属性 Code, 没有值的属性不出现
    /// </summary>
    Dictionary<string, object?> Attributes { get; }
}