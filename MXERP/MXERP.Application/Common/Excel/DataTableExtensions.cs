using System.Data;
using System.Reflection;
using MXERP.Application.Abstractions.Excel;
using Snow.Excel;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// DataTable 扩展: 把对象集合按属性声明顺序转成 DataTable(列名 = [ExcelColumn] 标注名, 未标注时属性名; 列类型 = 属性类型; Ignore = true 的属性跳过)
/// <para>对齐旧系统 <c>yjjdks.ToDataTable()</c> 的用法, 产物供 <see cref="IXlsWriter"/> 导出 .xls。</para>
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
        var table = new DataTable(tableName.IsNullOrWhiteSpace() ? typeof(T).Name : tableName);
        PropertyInfo[] properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead && property.GetIndexParameters().Length == 0)
            .Where(property => property.GetCustomAttribute<ExcelColumnAttribute>()?.Ignore is not true)
            .ToArray();

        foreach (PropertyInfo property in properties)
        {
            Type columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            DataColumn column = table.Columns.Add(property.Name, columnType);
            string? columnName = property.GetCustomAttribute<ExcelColumnAttribute>()?.Name;
            if (!columnName.IsNullOrWhiteSpace())
            {
                column.Caption = columnName;
            }
        }

        if (source is null)
        {
            return table;
        }

        foreach (T item in source)
        {
            var values = new object?[properties.Length];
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
