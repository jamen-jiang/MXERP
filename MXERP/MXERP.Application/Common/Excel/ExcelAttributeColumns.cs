using MXERP.Application.Attributes.Queries;
using MXERP.Application.SpecAttributes.Queries;
using Snow.Excel;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 属性列扩展: 把 EAV 属性表(产品类型 + 范围)查询结果翻译成 Snow 的动态列定义
/// </summary>
public static class ExcelAttributeColumns
{
    /// <summary>
    /// 把属性查询结果翻译成动态列定义
    /// </summary>
    /// <param name="attributes">属性列表(已按 Sort、Code 排序)</param>
    /// <returns>动态列定义</returns>
    public static List<ExcelColumn> ToExcelColumns(this IReadOnlyList<AttributeDto> attributes)
    {
        return [.. attributes.Select(attribute => new ExcelColumn(
            attribute.Code,
            attribute.Name.IsNullOrWhiteSpace() ? attribute.Code : attribute.Name,
            Order: attribute.Sort,
            Required: attribute.IsRequired))];
    }

    /// <summary>
    /// 把规格属性查询结果翻译成动态列定义
    /// </summary>
    /// <param name="attributes">规格属性列表(已按 Sort、Code 排序)</param>
    /// <returns>动态列定义</returns>
    public static List<ExcelColumn> ToExcelColumns(this IReadOnlyList<SpecAttributeDto> attributes)
    {
        return [.. attributes.Select(attribute => new ExcelColumn(
            attribute.Code,
            attribute.Name.IsNullOrWhiteSpace() ? attribute.Code : attribute.Name,
            Order: attribute.Sort,
            Required: true))];
    }

    /// <summary>
    /// 把属性与规格属性查询结果合并翻译成动态列定义
    /// </summary>
    /// <param name="specAttributes">规格属性列表(已按 Sort、Code 排序)</param>
    /// <param name="attributes">属性列表(已按 Sort、Code 排序)</param>
    /// <returns>动态列定义</returns>
    public static List<ExcelColumn> ToExcelColumns(
        this IReadOnlyList<SpecAttributeDto> specAttributes,
        IReadOnlyList<AttributeDto> attributes)
    {
        return
        [
            .. specAttributes.ToExcelColumns()
                .Concat(attributes.ToExcelColumns())
                .OrderBy(column => column.Order ?? int.MaxValue)
                .ThenBy(column => column.Key, StringComparer.OrdinalIgnoreCase)
        ];
    }
}
