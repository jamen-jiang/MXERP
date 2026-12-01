using System.Data;
using System.Reflection;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// DataTable 扩展: 把对象集合按属性声明顺序转成 DataTable(列名 = 属性名, 列类型 = 属性类型)
/// <para>对齐旧系统 <c>yjjdks.ToDataTable()</c> 的用法, 产物供 <see cref="DataTableExcelExporter"/> 导出 .xls。</para>
/// </summary>
public static class DataTableExtensions
{
    /// <summary>
    /// 对象集合转 DataTable
    /// </summary>
    /// <typeparam name="T">行对象类型</typeparam>
    /// <param name="source">数据源, 为空时只生成表结构</param>
    /// <param name="tableName">表名, 为空时用类型名</param>
    /// <returns>DataTable</returns>
    public static DataTable ToDataTable<T>(this IEnumerable<T>? source, string? tableName = null)
    {
        DataTable table = new(string.IsNullOrWhiteSpace(tableName) ? typeof(T).Name : tableName);
        PropertyInfo[] properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead && property.GetIndexParameters().Length == 0)
            .ToArray();

        foreach (PropertyInfo property in properties)
        {
            Type columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            table.Columns.Add(property.Name, columnType);
        }

        if (source is null)
        {
            return table;
        }

        foreach (T item in source)
        {
            object?[] values = new object?[properties.Length];
            for (int index = 0; index < properties.Length; index++)
            {
                object? value = properties[index].GetValue(item);
                values[index] = value ?? DBNull.Value;
            }

            table.Rows.Add(values);
        }

        return table;
    }
}
