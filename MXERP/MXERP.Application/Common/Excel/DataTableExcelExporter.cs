using System.Collections;
using System.Data;
using System.Globalization;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// DataTable 导出 Microsoft Excel(.xls) 文件
/// <para>对齐旧系统 <c>DataTable2MicrosoftExcel(DataTable, string)</c> 的列类型规则:
/// 数字列(System.Decimal/Double/Int16/Int32/Int64/Single)写成数值, 空值写 0;
/// System.DateTime 写成日期; 其余写成文本。表名为空或为 "table" 时工作表名用 DLDC。</para>
/// <para>旧实现走 OleDb + <c>Microsoft.ACE.OLEDB.12.0</c>(依赖本机安装 Office 数据组件),
/// 这里改用 NPOI 直接写 BIFF8 .xls, 产物格式与列类型一致, 但不再依赖本机驱动。</para>
/// </summary>
public static class DataTableExcelExporter
{
    /// <summary>
    /// 默认工作表名(对齐旧实现)
    /// </summary>
    private const string DefaultTableName = "DLDC";

    private const string DateFormat = "yyyy-mm-dd hh:mm:ss";

    /// <summary>
    /// 会被写成数值(double)的列类型
    /// </summary>
    private static readonly HashSet<string> NumericTypes = new(StringComparer.Ordinal)
    {
        "System.Decimal",
        "System.Double",
        "System.Int16",
        "System.Int32",
        "System.Int64",
        "System.Single",
    };

    /// <summary>
    /// DataTable2MicrosoftExcel 文件
    /// </summary>
    /// <param name="table">DataTable 对象</param>
    /// <param name="excelFilePath">Excel 文件路径(已存在则覆盖)</param>
    public static void DataTable2MicrosoftExcel(DataTable table, string excelFilePath)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(excelFilePath);

        string? directory = Path.GetDirectoryName(Path.GetFullPath(excelFilePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllBytes(excelFilePath, ToXlsBytes(table));
    }

    /// <summary>
    /// DataTable2MicrosoftExcel 内存流
    /// </summary>
    /// <param name="table">DataTable 对象</param>
    /// <returns>xls 文件字节</returns>
    public static byte[] ToXlsBytes(DataTable table)
    {
        ArgumentNullException.ThrowIfNull(table);

        HSSFWorkbook workbook = new();
        ICellStyle dateStyle = workbook.CreateCellStyle();
        dateStyle.DataFormat = workbook.CreateDataFormat().GetFormat(DateFormat);

        ISheet sheet = workbook.CreateSheet(ResolveSheetName(table.TableName));

        IRow headerRow = sheet.CreateRow(0);
        for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
        {
            headerRow.CreateCell(columnIndex).SetCellValue(table.Columns[columnIndex].ColumnName);
        }

        int rowIndex = 1;
        foreach (DataRow row in table.Rows)
        {
            IRow sheetRow = sheet.CreateRow(rowIndex);
            rowIndex++;

            for (int columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
            {
                ICell cell = sheetRow.CreateCell(columnIndex);
                object value = row[columnIndex];
                string columnType = table.Columns[columnIndex].DataType.ToString();

                if (string.Equals(columnType, "System.DateTime", StringComparison.Ordinal))
                {
                    if (value is null || value == DBNull.Value)
                    {
                        cell.SetCellValue(string.Empty);
                    }
                    else
                    {
                        cell.SetCellValue(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
                        cell.CellStyle = dateStyle;
                    }

                    continue;
                }

                if (NumericTypes.Contains(columnType))
                {
                    cell.SetCellValue(ToDouble(value));
                    continue;
                }

                cell.SetCellValue(ToText(value));
            }
        }

        using MemoryStream stream = new();
        workbook.Write(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// 数值列取值: 空字符串/空值写 0(对齐旧实现)
    /// </summary>
    private static double ToDouble(object? value)
    {
        if (value is null || value == DBNull.Value)
        {
            return 0D;
        }

        string? text = value.ToString()?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return 0D;
        }

        return double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double result)
            ? result
            : 0D;
    }

    /// <summary>
    /// 文本列取值: 去掉首尾空格
    /// </summary>
    private static string ToText(object? value)
    {
        if (value is null || value == DBNull.Value)
        {
            return string.Empty;
        }

        return value.ToString()?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// 工作表名: 空/table 时用 DLDC, 并去掉 Excel 非法字符、截断到 31 字符
    /// </summary>
    private static string ResolveSheetName(string? tableName)
    {
        string name = tableName?.Trim() ?? string.Empty;
        if (name.Length == 0 || name.Equals("table", StringComparison.CurrentCultureIgnoreCase))
        {
            name = DefaultTableName;
        }

        char[] invalidChars = ['\\', '/', '?', '*', '[', ']', ':'];
        foreach (char invalidChar in invalidChars)
        {
            name = name.Replace(invalidChar, '_');
        }

        return name.Length > 31 ? name[..31] : name;
    }
}
