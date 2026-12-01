namespace MXERP.Web.Loggings;

/// <summary>
/// UserAgent 解析(对标 Java 侧 UserAgentAnalyzer 的 AgentName / OperatingSystemName)
/// </summary>
internal static class UserAgentHelper
{
    private static readonly string[][] BrowserTokens =
    [
        ["MicroMessenger", "WeChat"],
        ["Edg/", "Microsoft Edge"],
        ["OPR/", "Opera"],
        ["Firefox/", "Firefox"],
        ["Chrome/", "Chrome"],
        ["Safari/", "Safari"],
        ["MSIE ", "Internet Explorer"],
        ["Trident/", "Internet Explorer"],
        ["PostmanRuntime", "Postman Runtime"],
        ["python-requests", "Python Requests"],
        ["okhttp", "okhttp"],
        ["curl/", "curl"],
    ];

    private static readonly string[][] OperatingSystemTokens =
    [
        ["Windows NT 10.0", "Windows 10"],
        ["Windows NT 6.3", "Windows 8.1"],
        ["Windows NT 6.2", "Windows 8"],
        ["Windows NT 6.1", "Windows 7"],
        ["Windows", "Windows"],
        ["Android", "Android"],
        ["iPhone", "iOS"],
        ["iPad", "iOS"],
        ["Mac OS X", "macOS"],
        ["Linux", "Linux"],
    ];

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

        return (Resolve(userAgent, BrowserTokens), Resolve(userAgent, OperatingSystemTokens));
    }

    private static string? Resolve(string userAgent, string[][] tokens)
    {
        foreach (string[] token in tokens)
        {
            if (userAgent.Contains(token[0], StringComparison.OrdinalIgnoreCase))
            {
                return token[1];
            }
        }

        return null;
    }
}
