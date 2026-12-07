using Snow.Exceptions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MXERP.Application.Common.Jobs;

/// <summary>
/// cron 表达式工具(对应 Java 的 Spring CronExpression 用法)
/// </summary>
/// <remarks>
/// 支持 5 段(minute hour day month week)与 6 段(second minute hour day month week);
/// 段内支持 * ? 单值 区间 列表 步长; 月份与星期支持英文缩写; 星期 0/7 都表示周日。
/// 日与星期同时受限时按"同时满足"处理(Spring 语义)。
/// </remarks>
public static class CronExpressionHelper
{
    private static readonly Dictionary<string, int> MonthNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["JAN"] = 1, ["FEB"] = 2, ["MAR"] = 3, ["APR"] = 4, ["MAY"] = 5, ["JUN"] = 6,
        ["JUL"] = 7, ["AUG"] = 8, ["SEP"] = 9, ["OCT"] = 10, ["NOV"] = 11, ["DEC"] = 12,
    };

    private static readonly Dictionary<string, int> WeekNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SUN"] = 0, ["MON"] = 1, ["TUE"] = 2, ["WED"] = 3, ["THU"] = 4, ["FRI"] = 5, ["SAT"] = 6,
    };

    /// <summary>
    /// 校验 cron 表达式, 为空时跳过校验(对应 Java 的 validateCron)
    /// </summary>
    /// <param name="cron">cron 表达式</param>
    public static void Validate(string? cron)
    {
        if (string.IsNullOrWhiteSpace(cron))
        {
            return;
        }

        if (!TryParse(cron, out _))
        {
            throw new UserFriendlyException("Cron表达式有误!");
        }
    }

    /// <summary>
    /// 计算下次执行时间(对应 Java 的 JobResponse.getNextTime)
    /// </summary>
    /// <param name="cron">cron 表达式</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="now">基准时间, 为空取当前时间</param>
    /// <returns>下次执行时间, 未启用或表达式无效时返回 null</returns>
    public static DateTime? GetNextTime(string? cron, bool isEnable, DateTime? now = null)
    {
        if (!isEnable || string.IsNullOrWhiteSpace(cron))
        {
            return null;
        }

        return TryParse(cron, out CronSchedule? schedule) ? schedule!.GetNext(now ?? DateTime.Now) : null;
    }

    /// <summary>
    /// 解析 cron 表达式
    /// </summary>
    /// <param name="cron">cron 表达式</param>
    /// <param name="schedule">解析结果</param>
    /// <returns>解析成功返回 true</returns>
    public static bool TryParse(string? cron, out CronSchedule? schedule)
    {
        schedule = null;
        if (string.IsNullOrWhiteSpace(cron))
        {
            return false;
        }

        string[] fields = cron.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (fields.Length == 5)
        {
            fields = ["0", .. fields];
        }

        if (fields.Length != 6)
        {
            return false;
        }

        try
        {
            schedule = new CronSchedule(
                ParseField(fields[0], 0, 59, null),
                ParseField(fields[1], 0, 59, null),
                ParseField(fields[2], 0, 23, null),
                ParseField(fields[3], 1, 31, null),
                ParseField(fields[4], 1, 12, MonthNames),
                ParseField(fields[5], 0, 6, WeekNames));
            return true;
        }
        catch (FormatException)
        {
            schedule = null;
            return false;
        }
    }

    private static bool[] ParseField(string field, int min, int max, Dictionary<string, int>? names)
    {
        bool[] mask = new bool[max - min + 1];
        foreach (string part in field.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            string body = part;
            int step = 1;
            int slash = body.IndexOf('/');
            if (slash >= 0)
            {
                if (!int.TryParse(body[(slash + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out step) || step <= 0)
                {
                    throw new FormatException("步长无效");
                }

                body = body[..slash];
            }

            int start;
            int end;
            if (body is "*" or "?")
            {
                start = min;
                end = max;
            }
            else if (body.Contains('-', StringComparison.Ordinal))
            {
                string[] range = body.Split('-');
                if (range.Length != 2)
                {
                    throw new FormatException("区间无效");
                }

                start = ParseValue(range[0], min, max, names);
                end = ParseValue(range[1], min, max, names);
            }
            else
            {
                start = ParseValue(body, min, max, names);
                end = step > 1 ? max : start;
            }

            if (start > end)
            {
                throw new FormatException("区间起点大于终点");
            }

            for (int value = start; value <= end; value += step)
            {
                mask[value - min] = true;
            }
        }

        return mask;
    }

    private static int ParseValue(string token, int min, int max, Dictionary<string, int>? names)
    {
        if (names is not null && names.TryGetValue(token, out int named))
        {
            return named;
        }

        if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            throw new FormatException("取值无效");
        }

        // 星期 7 与 0 同义(周日)
        if (max == 6 && value == 7)
        {
            value = 0;
        }

        if (value < min || value > max)
        {
            throw new FormatException("取值越界");
        }

        return value;
    }
}

/// <summary>
/// 解析后的 cron 调度
/// </summary>
public sealed class CronSchedule
{
    private readonly bool[] _seconds;
    private readonly bool[] _minutes;
    private readonly bool[] _hours;
    private readonly bool[] _days;
    private readonly bool[] _months;
    private readonly bool[] _weeks;

    /// <summary>
    /// 构造器
    /// </summary>
    internal CronSchedule(bool[] seconds, bool[] minutes, bool[] hours, bool[] days, bool[] months, bool[] weeks)
    {
        _seconds = seconds;
        _minutes = minutes;
        _hours = hours;
        _days = days;
        _months = months;
        _weeks = weeks;
    }

    /// <summary>
    /// 计算严格大于 now 的下一个执行时间
    /// </summary>
    /// <param name="now">基准时间</param>
    /// <returns>下次执行时间, 4 年内无匹配返回 null</returns>
    public DateTime? GetNext(DateTime now)
    {
        DateTime start = new(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Kind);

        for (int offset = 0; offset <= 1461; offset++)
        {
            DateTime day = start.Date.AddDays(offset);
            if (!_months[day.Month - 1] || !_days[day.Day - 1] || !_weeks[(int)day.DayOfWeek])
            {
                continue;
            }

            for (int hour = 0; hour < 24; hour++)
            {
                if (!_hours[hour])
                {
                    continue;
                }

                for (int minute = 0; minute < 60; minute++)
                {
                    if (!_minutes[minute])
                    {
                        continue;
                    }

                    for (int second = 0; second < 60; second++)
                    {
                        if (!_seconds[second])
                        {
                            continue;
                        }

                        DateTime candidate = day.AddHours(hour).AddMinutes(minute).AddSeconds(second);
                        if (candidate > start)
                        {
                            return candidate;
                        }
                    }
                }
            }
        }

        return null;
    }
}
