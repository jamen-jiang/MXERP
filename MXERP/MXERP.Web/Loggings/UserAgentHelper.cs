using UAParser;

namespace MXERP.Web.Loggings;

/// <summary>
/// UserAgent 解析(对标 Java 侧 UserAgentAnalyzer 的 AgentName / OperatingSystemName)
/// </summary>
internal static class UserAgentHelper
{
    private static readonly Parser Parser = Parser.GetDefault();

    /// <summary>
    /// 解析浏览器与操作系统名称
    /// </summary>
    /// <param name="userAgent">请求头中的 UserAgent</param>
    /// <returns>浏览器名称与操作系统名称, 解析不出返回 null</returns>
    public static (string? Browser, string? Os) Parse(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
        {
            return (null, null);
        }

        ClientInfo client = Parser.Parse(userAgent);
        return (Normalize(client.UA.Family), Normalize(client.OS.Family));
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) || string.Equals(value, "Other", StringComparison.OrdinalIgnoreCase)
            ? null
            : value;
    }
}
