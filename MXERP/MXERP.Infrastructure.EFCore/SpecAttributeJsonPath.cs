namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// 关键属性 JSON 列的路径构造。
/// </summary>
public static class SpecAttributeJsonPath
{
    /// <summary>
    /// 取该属性键对应的 JSON 路径, 形如 $.Sph。
    /// </summary>
    /// <param name="key">属性键名, 即 Attribute.Code</param>
    /// <returns>JSON 路径</returns>
    public static string Current(string key)
    {
        return "$." + key;
    }
}
