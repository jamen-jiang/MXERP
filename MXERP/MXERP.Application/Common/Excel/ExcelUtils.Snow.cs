using System.Globalization;
using System.Text;
using Snow.Excel;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 通用工具: Snow Excel 快照版本
/// </summary>
/// <remarks>
/// 与 ClosedXML 版本并存, 供已迁移到 Snow.Excel 的导出链路使用; 旧方法保持不动。
/// </remarks>
public static partial class ExcelUtils
{
    /// <summary>
    /// 生成合法且不重复的 sheet 名: 对应 Java 侧 ExcelUtils.safeSheetName
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="name">期望名称</param>
    /// <returns>可用名称</returns>
    public static string SafeSheetName(ExcelWorkbook workbook, string? name)
    {
        string sanitized = new((name ?? string.Empty).Where(x => x is not ('\\' or '/' or '?' or '*' or '[' or ']' or ':')).ToArray());

        if (sanitized.IsNullOrWhiteSpace())
        {
            sanitized = "Sheet";
        }

        if (sanitized.Length > MaxSheetNameLength)
        {
            sanitized = sanitized[..MaxSheetNameLength];
        }

        string candidate = sanitized;
        int suffix = 1;

        while (workbook.Sheets.Any(x => string.Equals(x.Name, candidate, StringComparison.OrdinalIgnoreCase)))
        {
            candidate = sanitized + " (" + suffix.ToString(CultureInfo.InvariantCulture) + ")";
            suffix++;
        }

        return candidate;
    }

    /// <summary>
    /// 批量追加工作表快照, 自动处理重名
    /// </summary>
    /// <param name="workbook">目标工作簿</param>
    /// <param name="sheets">待追加工作表</param>
    public static void AddSheets(ExcelWorkbook workbook, IEnumerable<ExcelSheet> sheets)
    {
        foreach (ExcelSheet sheet in sheets)
        {
            sheet.Name = SafeSheetName(workbook, sheet.Name);
            workbook.AddSheet(sheet);
        }
    }

    /// <summary>
    /// 按内容估算列宽: Snow.Excel 暂未提供列宽, 当前为空实现
    /// </summary>
    /// <param name="sheet">工作表</param>
    public static void AutoSetWidth(ExcelSheet sheet)
    {
        _ = sheet;
        // TODO: Snow.Excel 提供列宽后补齐
    }

    /// <summary>
    /// 全表加细边框: 对应 Java 侧 ExcelUtils.autoSetBorder
    /// </summary>
    /// <param name="sheet">工作表</param>
    public static void AutoSetBorder(ExcelSheet sheet)
    {
        int lastRow = sheet.LastRowNumber;
        int lastColumn = sheet.LastColumnNumber;

        if (lastRow == 0 || lastColumn == 0)
        {
            return;
        }

        for (int row = 1; row <= lastRow; row++)
        {
            for (int column = 1; column <= lastColumn; column++)
            {
                sheet.Cell(row, column).Style.Border = true;
            }
        }
    }

    /// <summary>
    /// 水平+垂直居中: 对应 Java 侧 buildCenterStyle
    /// </summary>
    /// <param name="cell">单元格</param>
    public static void ApplyCenter(ExcelCell cell)
    {
        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    }

    /// <summary>
    /// 按十六进制颜色填充: 对应 Java 侧 buildFillStyle, 解析失败不上色
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <param name="color">颜色文本</param>
    public static void ApplyFill(ExcelCell cell, string? color)
    {
        string hex = color?.Trim() ?? string.Empty;

        if (hex.StartsWith('#'))
        {
            hex = hex[1..];
        }

        if (hex.Length != 6 || !hex.All(Uri.IsHexDigit))
        {
            return;
        }

        cell.Style.BackgroundColor = "#" + hex.ToUpperInvariant();
    }

    /// <summary>
    /// 把一张 Map 表写入工作簿: 对应 Java 侧 ExcelUtils.writeMapSheet
    /// </summary>
    /// <param name="workbook">目标工作簿</param>
    /// <param name="sheetName">sheet 名</param>
    /// <param name="headers">列顺序</param>
    /// <param name="rows">行数据(列名 -> 值)</param>
    /// <returns>工作表</returns>
    public static ExcelSheet WriteMapSheet(
        ExcelWorkbook workbook,
        string sheetName,
        IReadOnlyList<string> headers,
        IReadOnlyList<Dictionary<string, object?>> rows)
    {
        ExcelSheet sheet = workbook.AddSheet(SafeSheetName(workbook, sheetName));

        // 表头: 加粗 + 居中; 行高/WrapText 暂不设置
        for (int index = 0; index < headers.Count; index++)
        {
            ExcelCell cell = sheet.Cell(1, index + 1);
            cell.Value = headers[index];
            cell.Style.FontBold = true;
            ApplyCenter(cell);
        }

        // 数据行: 居中; 行高暂不设置
        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            Dictionary<string, object?> row = rows[rowIndex];
            int rowNumber = rowIndex + 2;

            for (int index = 0; index < headers.Count; index++)
            {
                row.TryGetValue(headers[index], out object? value);
                ExcelCell cell = sheet.Cell(rowNumber, index + 1);
                SetCellValue(cell, value);
                ApplyCenter(cell);
            }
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
    public static void SetTextCell(ExcelSheet sheet, int row, int column, string value)
    {
        ExcelCell cell = sheet.Cell(row, column);
        cell.Value = value;
        ApplyCenter(cell);
    }

    /// <summary>
    /// 按值类型写单元格: 对应 Java 侧 setCellValueByType
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <param name="value">值</param>
    public static void SetCellValue(ExcelCell cell, object? value)
    {
        switch (value)
        {
            case null:
                cell.Value = string.Empty;
                break;
            case bool or int or long or double or decimal or float or string:
                cell.Value = value;
                break;
            default:
                cell.Value = value.ToString() ?? string.Empty;
                break;
        }
    }

    /// <summary>
    /// 1-based 列号转 Excel 列字母
    /// </summary>
    /// <param name="column">列号(1-based)</param>
    /// <returns>列字母, 如 1 -> A, 27 -> AA</returns>
    public static string GetColumnLetter(int column)
    {
        if (column < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(column), "列号必须 >= 1");
        }

        StringBuilder builder = new();

        while (column > 0)
        {
            int remainder = (column - 1) % 26;
            builder.Insert(0, (char)('A' + remainder));
            column = (column - 1) / 26;
        }

        return builder.ToString();
    }
}
