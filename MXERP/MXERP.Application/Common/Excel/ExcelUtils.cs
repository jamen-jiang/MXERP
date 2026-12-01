using System.Globalization;
using ClosedXML.Excel;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 通用工具: 逐条复刻 Java 侧 ExcelUtils
/// </summary>
/// <remarks>
/// <para>Java 侧是 POI 静态工具类; 这里改成 ClosedXML 版本, 只保留导出链路真正用到的方法。</para>
/// <para>字体统一 Calibri: ClosedXML 新建工作簿的默认字体不是 Calibri, 且中文字符会回落到等线, 所以必须显式设置。</para>
/// </remarks>
public static class ExcelUtils
{
    /// <summary>
    /// 列宽余量: 与 Java 侧 COLUMN_PADDING 一致
    /// </summary>
    public const int ColumnPadding = 4;

    /// <summary>
    /// 列宽上限(Excel 硬限制)
    /// </summary>
    public const int MaxColumnWidth = 255;

    /// <summary>
    /// sheet 名长度上限(Excel 硬限制为 31, 这里留 3 个字符给重名后缀)
    /// </summary>
    public const int MaxSheetNameLength = 28;

    /// <summary>
    /// 默认字体
    /// </summary>
    public const string DefaultFontName = "Calibri";

    /// <summary>
    /// 全工作簿统一字体: 对应 Java 侧 ExcelUtils.applyCalibriFont
    /// </summary>
    /// <param name="workbook">工作簿</param>
    public static void ApplyCalibriFont(XLWorkbook workbook)
    {
        foreach (IXLWorksheet sheet in workbook.Worksheets)
        {
            sheet.Style.Font.FontName = DefaultFontName;
        }
    }

    /// <summary>
    /// 把工作簿写成字节流: 对应 Java 侧 ExcelUtils.toBytes
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <returns>.xlsx 字节内容</returns>
    public static byte[] ToBytes(XLWorkbook workbook)
    {
        // 一个 sheet 都没有时先补一个, 否则 ClosedXML 保存会失败
        if (workbook.Worksheets.Count == 0)
        {
            workbook.Worksheets.Add("Sheet");
        }

        ApplyCalibriFont(workbook);

        using var buffer = new MemoryStream();
        workbook.SaveAs(buffer);

        return buffer.ToArray();
    }

    /// <summary>
    /// 字形加权估宽: 对应 Java 侧 ExcelUtils.displayWidth
    /// </summary>
    /// <param name="text">文本</param>
    /// <returns>字符宽度</returns>
    public static int DisplayWidth(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        double width = 0d;

        foreach (char character in text)
        {
            width += character switch
            {
                ' ' => 0.35d,
                'i' or 'l' or 'j' or 't' or 'f' or 'r' or 'I' or '|' or '!' or '.' or ',' or ':' or ';' or '\'' => 0.55d,
                'M' or 'W' or '@' or '%' or 'm' or 'w' => 1.5d,
                _ when character > 127 => 2d,
                _ => 0.95d,
            };
        }

        return (int)Math.Ceiling(width);
    }

    /// <summary>
    /// 按内容估算列宽: 对应 Java 侧 ExcelUtils.autoSetWidth
    /// </summary>
    /// <param name="sheet">工作表</param>
    public static void AutoSetWidth(IXLWorksheet sheet)
    {
        int lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        int lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;

        for (int column = 1; column <= lastColumn; column++)
        {
            int width = 10;

            for (int row = 1; row <= lastRow; row++)
            {
                width = Math.Max(width, DisplayWidth(sheet.Cell(row, column).GetFormattedString()) + ColumnPadding);
            }

            sheet.Column(column).Width = Math.Min(MaxColumnWidth, width);
        }
    }

    /// <summary>
    /// 全表加细边框: 对应 Java 侧 ExcelUtils.autoSetBorder
    /// </summary>
    /// <param name="sheet">工作表</param>
    public static void AutoSetBorder(IXLWorksheet sheet)
    {
        int lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        int lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;

        if (lastRow == 0 || lastColumn == 0)
        {
            return;
        }

        IXLRange range = sheet.Range(1, 1, lastRow, lastColumn);
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
    }

    /// <summary>
    /// 生成合法且不重复的 sheet 名: 对应 Java 侧 ExcelUtils.safeSheetName
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="name">期望名称</param>
    /// <returns>可用名称</returns>
    public static string SafeSheetName(XLWorkbook workbook, string? name)
    {
        string sanitized = new((name ?? string.Empty).Where(x => x is not ('\\' or '/' or '?' or '*' or '[' or ']' or ':')).ToArray());

        if (string.IsNullOrWhiteSpace(sanitized))
        {
            sanitized = "Sheet";
        }

        if (sanitized.Length > MaxSheetNameLength)
        {
            sanitized = sanitized[..MaxSheetNameLength];
        }

        string candidate = sanitized;
        int suffix = 1;

        while (workbook.Worksheets.Any(x => string.Equals(x.Name, candidate, StringComparison.OrdinalIgnoreCase)))
        {
            candidate = sanitized + " (" + suffix.ToString(CultureInfo.InvariantCulture) + ")";
            suffix++;
        }

        return candidate;
    }

    /// <summary>
    /// 水平+垂直居中: 对应 Java 侧 buildCenterStyle
    /// </summary>
    /// <param name="cell">单元格</param>
    public static void ApplyCenter(IXLCell cell)
    {
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }

    /// <summary>
    /// 按十六进制颜色填充: 对应 Java 侧 buildFillStyle, 解析失败不上色
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <param name="color">颜色文本</param>
    public static void ApplyFill(IXLCell cell, string? color)
    {
        string hex = color?.Trim() ?? string.Empty;

        if (hex.Length == 0)
        {
            return;
        }

        try
        {
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(hex.StartsWith('#') ? hex : "#" + hex);
            cell.Style.Fill.PatternType = XLFillPatternValues.Solid;
        }
        catch (Exception)
        {
            // 与 Java 一致: 颜色解析失败就只保留居中, 不上色
        }
    }

    /// <summary>
    /// 把一张 Map 表写入工作簿: 对应 Java 侧 ExcelUtils.writeMapSheet
    /// </summary>
    /// <param name="workbook">目标工作簿</param>
    /// <param name="sheetName">sheet 名</param>
    /// <param name="headers">列顺序</param>
    /// <param name="rows">行数据(列名 -> 值)</param>
    /// <returns>工作表</returns>
    public static IXLWorksheet WriteMapSheet(
        XLWorkbook workbook,
        string sheetName,
        IReadOnlyList<string> headers,
        IReadOnlyList<Dictionary<string, object?>> rows)
    {
        IXLWorksheet sheet = workbook.Worksheets.Add(SafeSheetName(workbook, sheetName));
        sheet.Style.Font.FontName = DefaultFontName;

        // 表头: 加粗 + 居中 + 自动换行, 行高 24
        for (int index = 0; index < headers.Count; index++)
        {
            IXLCell cell = sheet.Cell(1, index + 1);
            cell.Value = headers[index];
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.WrapText = true;
            ApplyCenter(cell);
        }

        sheet.Row(1).Height = 24d;

        // 数据行: 行高 20
        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            Dictionary<string, object?> row = rows[rowIndex];
            int rowNumber = rowIndex + 2;

            for (int index = 0; index < headers.Count; index++)
            {
                row.TryGetValue(headers[index], out object? value);
                IXLCell cell = sheet.Cell(rowNumber, index + 1);
                SetCellValue(cell, value);
                ApplyCenter(cell);
            }

            sheet.Row(rowNumber).Height = 20d;
        }

        AutoSetWidth(sheet);
        return sheet;
    }

    /// <summary>
    /// 写文本单元格并居中
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <param name="row">行号(1-based)</param>
    /// <param name="column">列号(1-based)</param>
    /// <param name="value">文本</param>
    public static void SetTextCell(IXLWorksheet sheet, int row, int column, string value)
    {
        IXLCell cell = sheet.Cell(row, column);
        cell.Value = value;
        ApplyCenter(cell);
    }

    /// <summary>
    /// 按值类型写单元格: 对应 Java 侧 setCellValueByType
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <param name="value">值</param>
    public static void SetCellValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                cell.Value = string.Empty;
                break;
            case bool boolean:
                cell.Value = boolean;
                break;
            case int integer:
                cell.Value = integer;
                break;
            case long longValue:
                cell.Value = longValue;
                break;
            case double doubleValue:
                cell.Value = doubleValue;
                break;
            case decimal decimalValue:
                cell.Value = decimalValue;
                break;
            case float floatValue:
                cell.Value = floatValue;
                break;
            default:
                cell.Value = value.ToString() ?? string.Empty;
                break;
        }
    }
}
