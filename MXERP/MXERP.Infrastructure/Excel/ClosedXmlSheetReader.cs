using System.Globalization;
using ClosedXML.Excel;
using MXERP.Common.Excel;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Excel;

/// <summary>
/// Excel 工作表快照读取端口的 ClosedXML 实现: 与 Java 侧 PoiExcelSheetReader 对应
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
[ExposeServices(typeof(IExcelSheetReader), IncludeSelf = true)]
public sealed class ClosedXmlExcelSheetReader : IExcelSheetReader
{
    /// <inheritdoc />
    public List<IExcelSheetSnapshot> Read(byte[] buffer)
    {
        using var workbook = new XLWorkbook(new MemoryStream(buffer));
        var snapshots = new List<IExcelSheetSnapshot>(workbook.Worksheets.Count);

        foreach (IXLWorksheet sheet in workbook.Worksheets)
        {
            snapshots.Add(new ClosedXmlSheetSnapshot(sheet));
        }

        return snapshots;
    }

    /// <summary>
    /// 单个工作表的只读快照
    /// </summary>
    private sealed class ClosedXmlSheetSnapshot : IExcelSheetSnapshot
    {
        private readonly string[,] _values;
        private readonly string?[,] _fills;

        /// <summary>
        /// 构造器: 立即把单元格文本与填充色复制到内存, 避免工作簿释放后访问
        /// </summary>
        /// <param name="sheet">工作表</param>
        public ClosedXmlSheetSnapshot(IXLWorksheet sheet)
        {
            Name = sheet.Name;
            LastRowNumber = sheet.LastRowUsed()?.RowNumber() ?? 0;
            LastColumnNumber = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
            Pictures = ReadPictures(sheet);

            _values = new string[LastRowNumber + 1, LastColumnNumber + 1];
            _fills = new string?[LastRowNumber + 1, LastColumnNumber + 1];

            for (var row = 1; row <= LastRowNumber; row++)
            {
                for (var col = 1; col <= LastColumnNumber; col++)
                {
                    IXLCell cell = sheet.Cell(row, col);
                    _values[row, col] = cell.HasFormula
                        ? (cell.CachedValue.ToString() ?? string.Empty).Trim()
                        : (cell.GetFormattedString() ?? string.Empty).Trim();
                    _fills[row, col] = ReadFill(cell);
                }
            }
        }

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public int LastRowNumber { get; }

        /// <inheritdoc />
        public int LastColumnNumber { get; }

        /// <inheritdoc />
        public IReadOnlyDictionary<string, byte[]> Pictures { get; }

        /// <inheritdoc />
        public string Cell(int row, int col)
        {
            if (row < 1 || col < 1 || row > LastRowNumber || col > LastColumnNumber)
            {
                return string.Empty;
            }

            return _values[row, col] ?? string.Empty;
        }

        /// <inheritdoc />
        public string? FillColorHex(int row, int col)
        {
            if (row < 1 || col < 1 || row > LastRowNumber || col > LastColumnNumber)
            {
                return null;
            }

            return _fills[row, col];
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
}
