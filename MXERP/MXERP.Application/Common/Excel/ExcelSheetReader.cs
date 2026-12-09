using System.Globalization;
using ClosedXML.Excel;
using MXERP.Common.Excel;
using Snow.DependencyInjection;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 工作表快照读取器: 用 ClosedXML 读取, 与 Java 侧 PoiExcelSheetReader 对应
/// </summary>
[ScopedService]
public sealed class ClosedXmlExcelSheetReader
{
    /// <summary>
    /// 读取 Excel 全部工作表快照
    /// </summary>
    /// <param name="buffer">Excel 字节内容</param>
    /// <returns>工作表快照列表</returns>
    public List<ExcelSheet> Read(byte[] buffer)
    {
        using var workbook = new XLWorkbook(new MemoryStream(buffer));
        var snapshots = new List<ExcelSheet>(workbook.Worksheets.Count);

        foreach (IXLWorksheet sheet in workbook.Worksheets)
        {
            snapshots.Add(ReadSheet(sheet));
        }

        return snapshots;
    }

    /// <summary>
    /// 读取单个工作表为只读快照
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>工作表快照</returns>
    private static ExcelSheet ReadSheet(IXLWorksheet sheet)
    {
        string name = sheet.Name;
        int lastRowNumber = sheet.LastRowUsed()?.RowNumber() ?? 0;
        int lastColumnNumber = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        IReadOnlyDictionary<string, byte[]> pictures = ReadPictures(sheet);

        var cells = new List<ExcelCell>();

        for (var row = 1; row <= lastRowNumber; row++)
        {
            for (var col = 1; col <= lastColumnNumber; col++)
            {
                IXLCell cell = sheet.Cell(row, col);
                string value = cell.HasFormula
                    ? (cell.CachedValue.ToString() ?? string.Empty).Trim()
                    : (cell.GetFormattedString() ?? string.Empty).Trim();
                string? fill = ReadFill(cell);

                if (value.Length > 0 || fill is not null)
                {
                    cells.Add(new ExcelCell(row, col, value, fill));
                }
            }
        }

        return new ExcelSheet(name, lastRowNumber, lastColumnNumber, cells, pictures);
    }

    /// <summary>
    /// 读取单元格填充色
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <returns>十六进制填充色</returns>
    private static string? ReadFill(IXLCell cell)
    {
        XLColor color = cell.Style.Fill.BackgroundColor;

        if (color == XLColor.NoColor)
        {
            return null;
        }

        if (color.ColorType == XLColorType.Theme)
        {
            return null;
        }

        return color.Color.ToArgb().ToString("X8", CultureInfo.InvariantCulture)[2..].ToUpperInvariant() switch
        {
            var hex when hex == "FFFFFF" => null,
            var hex when string.IsNullOrEmpty(hex) => null,
            var hex => "#" + hex,
        };
    }

    /// <summary>
    /// 读取工作表图片
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>图片字典</returns>
    private static IReadOnlyDictionary<string, byte[]> ReadPictures(IXLWorksheet sheet)
    {
        var pictures = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var index = 1;

        foreach (var picture in sheet.Pictures)
        {
            using var stream = new MemoryStream();
            picture.ImageStream.Position = 0;
            picture.ImageStream.CopyTo(stream);

            string name = string.IsNullOrWhiteSpace(picture.Name)
                ? "image" + index.ToString(CultureInfo.InvariantCulture) + ".png"
                : picture.Name;

            pictures[name] = stream.ToArray();
            index++;
        }

        return pictures;
    }
}
