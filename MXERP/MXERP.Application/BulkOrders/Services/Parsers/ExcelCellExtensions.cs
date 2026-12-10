using System.Globalization;
using Snow.Excel;

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// 批量订单导入的单元格取值扩展: 脏数据按 0 或 null 处理, 保证单个单元格错误不中断整份导入
/// </summary>
public static class ExcelCellExtensions
{
    /// <summary>
    /// ISO 日期时间候选格式(依次尝试)
    /// </summary>
    private static readonly string[] IsoDateTimeFormats =
    [
        "yyyy-MM-dd'T'HH:mm:ss",
        "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF",
        "yyyy-MM-dd'T'HH:mm",
    ];

    /// <summary>
    /// 取单元格数值, 空或无法识别返回 0
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <returns>数值</returns>
    public static double ToDouble(this ExcelCell cell)
    {
        return cell.TryGetValue<double>(out double value) ? value : 0d;
    }

    /// <summary>
    /// 取单元格整数, 空或无法识别(含小数)返回 0
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <returns>整数</returns>
    public static int ToInt(this ExcelCell cell)
    {
        return cell.TryGetValue<int>(out int value) ? value : 0;
    }

    /// <summary>
    /// 取单元格日期: 日期单元格直接用原值, 文本单元格按 ISO / yyyy-MM-dd 解析, 拿不到返回 null
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <returns>日期; 空或无法识别返回 null</returns>
    public static DateTime? ToDateTime(this ExcelCell cell)
    {
        if (cell.Value is DateTime dateTime)
        {
            return dateTime;
        }

        string text = cell.GetString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        if (DateTime.TryParseExact(text, IsoDateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTimeValue))
        {
            return dateTimeValue;
        }

        if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }
}
