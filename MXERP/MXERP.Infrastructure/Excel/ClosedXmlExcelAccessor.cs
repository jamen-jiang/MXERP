using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Domain.Attributes;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Attribute = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Infrastructure.Excel;

/// <summary>
/// Excel 读写端口的 ClosedXML 实现: 与 Java 侧 PoiExcelAccessor 的列模型规则一致
/// <para>列模型按 ExcelPropertyAttribute 收集: 有标注用标注, 没标注的公共属性不参与, ExcelIgnoreAttribute 排除。
/// 模板只有一行表头(取 <see cref="ExcelPropertyAttribute.Name"/>, 为空回退属性名), 表头居中且无底色, 标了 [Required] 的列表头字体标红;
/// 导入同样按表头名称绑定。读导入文件时注入 <see cref="IAttributeRepository"/>, 把 EAV 属性列按「产品类型 + 属性范围」
/// 展开进 <see cref="IExcelAttributeRow.Attributes"/>。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class ClosedXmlExcelAccessor : IExcelAccessor
{

    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储: 读取导入文件 / 导出模板时展开 EAV 属性列</param>
    public ClosedXmlExcelAccessor(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    /// <inheritdoc />
    public List<T> ReadExcel<T>(Stream stream)
        where T : new()
    {
        return Bind<T>(ReadRawExcel(stream));
    }

    /// <inheritdoc />
    public async Task<List<T>> ReadExcelAsync<T>(Stream stream, string? productType, AttributeScopeEnum scope, CancellationToken cancellationToken = default)
        where T : class, IExcelAttributeRow, new()
    {
        List<Dictionary<string, object?>> rows = ReadRawExcel(stream);
        List<T> items = Bind<T>(rows);

        if (items.Count == 0
            || string.IsNullOrWhiteSpace(productType)
            || !Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsedType))
        {
            return items;
        }

        List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(parsedType.ToString(), scope.ToString(), cancellationToken);

        if (attributes.Count == 0)
        {
            return items;
        }

        List<Attribute> orderedAttributes = [.. attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal)];

        for (int index = 0; index < items.Count; index++)
        {
            Dictionary<string, object?> row = rows[index];

            foreach (Attribute attribute in orderedAttributes)
            {
                object? value = NormalizeCellValue(row, HeaderName(attribute));

                if (value is null)
                {
                    continue;
                }

                items[index].Attributes[attribute.Code] = value;
            }
        }

        return items;
    }

    /// <inheritdoc />
    public List<Dictionary<string, object?>> ReadRawExcel(Stream stream)
    {
        try
        {
            using var workbook = new XLWorkbook(stream);
            IXLWorksheet sheet = workbook.Worksheets.First();
            List<Dictionary<string, object?>> rows = [];

            // 单行表头: 第一行就是列名
            IXLRow headerRow = sheet.Row(1);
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

            int lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;

            for (int rowNumber = 2; rowNumber <= lastRow; rowNumber++)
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
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"解析 Excel 失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public byte[] WriteExcel<T>(IReadOnlyList<T> data)
    {
        return BuildWorkbook(data, typeof(T));
    }

    /// <inheritdoc />
    public byte[] WriteTemplateExcel<T>()
    {
        return BuildTemplate(BuildTemplateColumns(typeof(T)));
    }

    /// <inheritdoc />
    public async Task<byte[]> WriteTemplateExcelAsync<T>(string? productType, AttributeScopeEnum scope, CancellationToken cancellationToken = default)
        where T : class
    {
        List<Attribute> attributes = [];

        if (Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsedType))
        {
            List<Attribute> list = await _attributeRepository.GetListByProductTypeAndScopeAsync(parsedType.ToString(), scope.ToString(), cancellationToken);
            attributes = [.. list.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal)];
        }

        bool hasAttributes = typeof(IExcelAttributeRow).IsAssignableFrom(typeof(T));
        List<TemplateColumn> columns = [];

        foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (hasAttributes && property.Name == nameof(IExcelAttributeRow.Attributes))
            {
                columns.AddRange(attributes.Select(x => new TemplateColumn(HeaderName(x), x.IsRequired)));
                continue;
            }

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

            columns.Add(new TemplateColumn(HeaderName(attribute, property), property.GetCustomAttribute<RequiredAttribute>(inherit: true) is not null));
        }

        return BuildTemplate(columns);
    }

    private static byte[] BuildTemplate(IReadOnlyList<TemplateColumn> columns)
    {
        using var workbook = new XLWorkbook();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        for (int index = 0; index < columns.Count; index++)
        {
            TemplateColumn column = columns[index];
            int columnNumber = index + 1;

            IXLCell titleCell = sheet.Cell(1, columnNumber);
            titleCell.Value = column.Title;
            ApplyHeaderStyle(titleCell, column.Required);

            // 列宽按标题长度估: 一个汉字算 2, 再留 4 个字符余量
            sheet.Column(columnNumber).Width = Math.Min(60, DisplayWidth(column.Title) + 4);
        }

        using var buffer = new MemoryStream();
        workbook.SaveAs(buffer);

        return buffer.ToArray();
    }

    private static void ApplyHeaderStyle(IXLCell cell, bool required)
    {
        cell.Style.Font.Bold = true;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        // 必填列的列名标红, 其余列保持默认黑色(表头不再填充底色)
        if (required)
        {
            cell.Style.Font.FontColor = XLColor.Red;
        }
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

    private static byte[] BuildWorkbook<T>(IReadOnlyList<T>? data, Type type)
    {
        List<ExcelColumn> columns = BuildColumns(type);

        using var workbook = new XLWorkbook();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        for (int index = 0; index < columns.Count; index++)
        {
            ExcelColumn column = columns[index];
            int columnNumber = index + 1;

            IXLCell titleCell = sheet.Cell(1, columnNumber);
            titleCell.Value = column.Title;
            ApplyHeaderStyle(titleCell, column.Required);

            // 列宽按标题长度估: 一个汉字算 2, 再留 4 个字符余量
            sheet.Column(columnNumber).Width = Math.Min(60, DisplayWidth(column.Title) + 4);
        }

        if (data is not null)
        {
            for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
            {
                T item = data[rowIndex];
                int rowNumber = 2 + rowIndex;

                for (int index = 0; index < columns.Count; index++)
                {
                    object? value = columns[index].GetValue(item);

                    if (value is null)
                    {
                        continue;
                    }

                    IXLCell cell = sheet.Cell(rowNumber, index + 1);
                    cell.Value = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }
            }
        }

        using var buffer = new MemoryStream();
        workbook.SaveAs(buffer);

        return buffer.ToArray();
    }

    private static List<T> Bind<T>(List<Dictionary<string, object?>> rows)
        where T : new()
    {
        List<ExcelColumn> columns = BuildColumns(typeof(T));
        List<T> result = new(rows.Count);

        foreach (Dictionary<string, object?> row in rows)
        {
            T item = new();

            foreach (ExcelColumn column in columns)
            {
                if (!row.TryGetValue(column.Title, out object? value) || value is null)
                {
                    continue;
                }

                column.SetValue(item, value);
            }

            result.Add(item);
        }

        return result;
    }

    private static object? NormalizeCellValue(Dictionary<string, object?> row, string name)
    {
        if (!row.TryGetValue(name, out object? value) || value is null)
        {
            return null;
        }

        if (value is string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }

        return value;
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

            string title = HeaderName(attribute, property);

            columns.Add(new ExcelColumn(title, property.GetCustomAttribute<RequiredAttribute>(inherit: true) is not null, property));
        }

        return columns;
    }

    private static List<TemplateColumn> BuildTemplateColumns(Type type)
    {
        List<TemplateColumn> columns = [];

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

            columns.Add(new TemplateColumn(HeaderName(attribute, property), property.GetCustomAttribute<RequiredAttribute>(inherit: true) is not null));
        }

        return columns;
    }

    private static string HeaderName(ExcelPropertyAttribute attribute, PropertyInfo property)
    {
        return string.IsNullOrWhiteSpace(attribute.Name) ? property.Name : attribute.Name!;
    }

    private static string HeaderName(Attribute attribute)
    {
        return string.IsNullOrWhiteSpace(attribute.Name) ? attribute.Code : attribute.Name!;
    }

    private sealed record TemplateColumn(string Title, bool Required);

    private sealed record ExcelColumn(string Title, bool Required, PropertyInfo Property)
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
                // 单元格类型与目标类型对不上时按文本再试一次, 仍失败则抛出可读错误
                string text = JsonSerializer.Serialize(value);
                throw new UserFriendlyException($"列[{Title}]的值无法转换: {text}");
            }
        }
    }
}
