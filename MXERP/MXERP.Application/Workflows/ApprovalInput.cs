using System;
using System.Globalization;
using System.Text.Json;
using Elsa.Workflows;

namespace MXERP.Application.Workflows;

/// <summary>
/// 审批流程输入读取(Start 的 input / Resume 的 input 都从这里取)
/// </summary>
internal static class ApprovalInput
{
    /// <summary>
    /// 读取字符串输入, 不存在返回空字符串
    /// </summary>
    public static string GetString(ActivityExecutionContext context, string key)
    {
        object? value = GetRaw(context, key);
        return value switch
        {
            null => string.Empty,
            JsonElement element => element.ValueKind == JsonValueKind.Null ? string.Empty : element.ToString(),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
        };
    }

    /// <summary>
    /// 读取可空字符串输入
    /// </summary>
    public static string? GetNullableString(ActivityExecutionContext context, string key)
    {
        object? value = GetRaw(context, key);
        if (value is null || (value is JsonElement element && element.ValueKind == JsonValueKind.Null))
        {
            return null;
        }

        string text = value is JsonElement json ? json.ToString() : Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    /// <summary>
    /// 读取 long 输入, 不存在返回 0
    /// </summary>
    public static long GetInt64(ActivityExecutionContext context, string key)
    {
        object? value = GetRaw(context, key);
        if (value is null)
        {
            return 0L;
        }

        if (value is JsonElement element)
        {
            return element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out long jsonValue)
                ? jsonValue
                : 0L;
        }

        try
        {
            return Convert.ToInt64(value, CultureInfo.InvariantCulture);
        }
        catch (Exception) when (value is string)
        {
            return 0L;
        }
    }

    private static object? GetRaw(ActivityExecutionContext context, string key)
    {
        return context.WorkflowExecutionContext.Input.TryGetValue(key, out object? value) ? value : null;
    }
}
