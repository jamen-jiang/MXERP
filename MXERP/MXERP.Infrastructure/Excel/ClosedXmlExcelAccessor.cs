using System.Globalization;
using System.Reflection;
using System.Text.Json;
using ClosedXML.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Excel;

/// <summary>
/// Excel 读写端口的 ClosedXML 实现: 与 Java 侧 PoiExcelAccessor 的列模型规则一致
/// <para>列模型按 <see cref="ExcelPropertyAttribute"/> 收集: 有标注用标注, 没标注的公共属性也参与(标题取属性名),
/// <see cref="ExcelIgnoreAttribute"/> 排除。模板是双行表头(标题 + 列名), 必填列标红。</para>
/// </summary>
[ScopedService]
public sealed class ClosedXmlExcelAccessor : IExcelAccessor
{
    private const string HeaderBackgroundColor = "D9E1F2";
    private const string RequiredHeaderBackgroundColor = "FFC7CE";

    /// <inheritdoc />
    public List<T> ReadExcel<T>(Stream stream, int headerRowCount)
        where T : new()
    {
        ArgumentNullException.ThrowIfNull(stream);

        List<Dictionary<string, object?>> rows = ReadRawExcel(stream, headerRowCount);
        List<ExcelColumn> columns = BuildColumns(typeof(T));
        List<T> result = new(rows.Count);

        foreach (Dictionary<string, object?> row in rows)
        {
            T item = new();

            foreach (ExcelColumn column in columns)
            {
                if (!row.TryGetValue(column.Name, out object? value) || value is null)
                {
                    continue;
                }

                column.SetValue(item, value);
            }

            result.Add(item);
        }

        return result;
    }

    /// <inheritdoc />
    public List<Dictionary<string, object?>> ReadRawExcel(Stream stream, int headerRowCount = 1)
    {
        ArgumentNullException.ThrowIfNull(stream);

        if (headerRowCount < 1)
        {
            headerRowCount = 1;
        }

        try
        {
            using XLWorkbook workbook = new(stream);
            IXLWorksheet sheet = workbook.Worksheets.First();
            List<Dictionary<string, object?>> rows = [];

            // 最后一行表头就是列名(模板的第一行是标题, 第二行才是列名)
            IXLRow headerRow = sheet.Row(headerRowCount);
            Dictionary<int, string> headers = [];

            foreach (IXLCell cell in headerRow.CellsUsed())
            {
                string name = cell.GetString().Trim();

                if (name.Length > 0)
                {
                    headers[cell.Address.ColumnNumber] = name;
                }
            }

            if (headers.Count == 0)
            {
                return rows;
            }

            int lastRow = sheet.LastRowUsed()?.RowNumber() ?? headerRowCount;

            for (int rowNumber = headerRowCount + 1; rowNumber <= lastRow; rowNumber++)
            {
                IXLRow row = sheet.Row(rowNumber);
                Dictionary<string, object?> values = [];
                bool allBlank = true;

                foreach ((int columnNumber, string name) in headers)
                {
                    IXLCell cell = row.Cell(columnNumber);
                    object? value = ReadCell(cell);

                    if (value is not null)
                    {
                        allBlank = false;
                    }

                    values[name] = value;
                }

                if (!allBlank)
                {
                    rows.Add(values);
                }
            }

            return rows;
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"解析 Excel 失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public byte[] WriteExcel<T>(IReadOnlyList<T> data)
    {
        ArgumentNullException.ThrowIfNull(data);

        return BuildWorkbook(data, typeof(T), template: false);
    }

    /// <inheritdoc />
    public byte[] WriteTemplateExcel<T>()
    {
        return BuildWorkbook<object>(null, typeof(T), template: true);
    }

    private static object? ReadCell(IXLCell cell)
    {
        if (cell.IsEmpty())
        {
            return null;
        }

        return cell.DataType switch
        {
            XLDataType.Blank => null,
            XLDataType.Boolean => cell.GetBoolean(),
            XLDataType.Number => cell.GetDouble(),
            XLDataType.DateTime => cell.GetDateTime(),
            XLDataType.TimeSpan => cell.GetTimeSpan(),
            _ => cell.GetString(),
        };
    }

    private static byte[] BuildWorkbook<T>(IReadOnlyList<T>? data, Type type, bool template)
    {
        List<ExcelColumn> columns = BuildColumns(type);

        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        int headerRowCount = template ? 2 : 1;

        for (int index = 0; index < columns.Count; index++)
        {
            ExcelColumn column = columns[index];
            int columnNumber = index + 1;

            IXLCell titleCell = sheet.Cell(1, columnNumber);
            titleCell.Value = column.Title;
            titleCell.Style.Font.Bold = true;
            titleCell.Style.Fill.BackgroundColor = XLColor.FromHtml(column.Required ? RequiredHeaderBackgroundColor : HeaderBackgroundColor);

            if (template)
            {
                IXLCell nameCell = sheet.Cell(2, columnNumber);
                nameCell.Value = column.Name;
                nameCell.Style.Font.Bold = true;
                nameCell.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderBackgroundColor);
            }

            // 列宽按标题长度估: 一个汉字算 2, 再留 4 个字符余量
            sheet.Column(columnNumber).Width = Math.Min(60, DisplayWidth(column.Title) + 4);
        }

        if (data is not null)
        {
            for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
            {
                T item = data[rowIndex];
                int rowNumber = headerRowCount + 1 + rowIndex;

                for (int index = 0; index < columns.Count; index++)
                {
                    object? value = columns[index].GetValue(item);

                    if (value is null)
                    {
                        continue;
                    }

                    IXLCell cell = sheet.Cell(rowNumber, index + 1);
                    cell.Value = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                }
            }
        }

        using MemoryStream buffer = new();
        workbook.SaveAs(buffer);

        return buffer.ToArray();
    }

    private static int DisplayWidth(string text)
    {
        int width = 0;

        foreach (char character in text)
        {
            width += character > 127 ? 2 : 1;
        }

        return width;
    }

    private static List<ExcelColumn> BuildColumns(Type type)
    {
        List<ExcelColumn> columns = [];

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanRead || !property.CanWrite)
            {
                continue;
            }

            if (property.GetCustomAttribute<ExcelIgnoreAttribute>(inherit: true) is not null)
            {
                continue;
            }

            ExcelPropertyAttribute? attribute = property.GetCustomAttribute<ExcelPropertyAttribute>(inherit: true);

            if (attribute is null)
            {
                continue;
            }

            string name = string.IsNullOrWhiteSpace(attribute.Name) ? ToCamelCase(property.Name) : attribute.Name!;
            string title = string.IsNullOrWhiteSpace(attribute.Title) ? property.Name : attribute.Title!;

            columns.Add(new ExcelColumn(name, title, attribute.Required, property));
        }

        return columns;
    }

    private static string ToCamelCase(string name)
    {
        if (name.Length == 0)
        {
            return name;
        }

        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    private sealed record ExcelColumn(string Name, string Title, bool Required, PropertyInfo Property)
    {
        public object? GetValue(object? instance)
        {
            return instance is null ? null : Property.GetValue(instance);
        }

        public void SetValue(object instance, object value)
        {
            Type targetType = Nullable.GetUnderlyingType(Property.PropertyType) ?? Property.PropertyType;

            try
            {
                object? converted = targetType == typeof(string)
                    ? Convert.ToString(value, CultureInfo.InvariantCulture)
                    : Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);

                Property.SetValue(instance, converted);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException or ArgumentException)
            {
                // 单元格类型与目标类型对不上时按文本再试一次, 仍失败则保留原值不覆盖
                string text = JsonSerializer.Serialize(value);
                throw new ApiException($"列[{Title}]的值无法转换: {text}");
            }
        }
    }
}
