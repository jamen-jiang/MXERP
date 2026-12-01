using System.Text.Json;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 属性值归一化: 把 JSON 反序列化得到的 JsonElement 还原成 CLR 原生类型
/// </summary>
/// <remarks>
/// <para>命令里的属性字典由 System.Text.Json 绑定, 值默认是 <see cref="JsonElement"/>,
/// 直接交给领域服务会把 {"ValueKind":1} 之类的结构写进 JSON 列, 因此先归一。</para>
/// <para>对应 Java 侧 Jackson 反序列化到 TreeMap&lt;String, Object&gt; 得到原生类型的语义。</para>
/// </remarks>
internal static class AttributeValueNormalizer
{
    /// <summary>
    /// 归一属性字典
    /// </summary>
    /// <param name="attributes">原始属性字典</param>
    /// <returns>按 Ordinal 排序的属性字典, 空时返回 null</returns>
    public static SortedDictionary<string, object?>? Normalize(Dictionary<string, object?>? attributes)
    {
        if (attributes is null || attributes.Count == 0)
        {
            return null;
        }

        SortedDictionary<string, object?> result = new(StringComparer.Ordinal);
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (string.IsNullOrWhiteSpace(pair.Key))
            {
                continue;
            }

            result[pair.Key] = NormalizeValue(pair.Value);
        }

        return result.Count == 0 ? null : result;
    }

    private static object? NormalizeValue(object? value)
    {
        if (value is null)
        {
            return null;
        }

        if (value is not JsonElement element)
        {
            return value;
        }

        switch (element.ValueKind)
        {
            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
                return null;
            case JsonValueKind.String:
                return element.GetString();
            case JsonValueKind.True:
                return true;
            case JsonValueKind.False:
                return false;
            case JsonValueKind.Number:
                if (element.TryGetInt64(out long longValue))
                {
                    return longValue;
                }

                return element.TryGetDecimal(out decimal decimalValue) ? decimalValue : element.GetDouble();
            default:
                return element.GetRawText();
        }
    }
}
