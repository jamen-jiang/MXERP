namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// 仅供 EF Core LINQ 翻译使用的 JSON 函数。
/// </summary>
public static class JsonFunctions
{
    /// <summary>
    /// 读取 JSON 列的指定路径值。
    /// </summary>
    public static string? JsonValue(string column, string path)
    {
        throw new NotSupportedException("Only for LINQ translation.");
    }
}
