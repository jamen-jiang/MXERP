namespace MXERP.Application.Common.Attributes;

/// <summary>
/// 属性读取: 从动态属性字典取值
/// </summary>
public static class AttributeValueReader
{
    /// <summary>
    /// 按属性键取值
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="name">属性名</param>
    /// <returns>属性值, 不存在返回 null</returns>
    public static object? Get(IReadOnlyDictionary<string, object?>? attributes, string name)
    {
        if (attributes is null)
        {
            return null;
        }

        if (attributes.TryGetValue(name, out object? value))
        {
            return value;
        }

        // JSON 落库时键名可能被转成 camelCase(SPH -> sph), 这里按忽略大小写再兜一次
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }
}
