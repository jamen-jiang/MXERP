using Microsoft.Extensions.Configuration;

namespace MXERP.Application.Config;

/// <summary>
/// 报表配置(对应 Java 侧 AppConfig.PdfReportConfig)
/// </summary>
public sealed class PdfReportConfig
{
    /// <summary>
    /// 配置节名称
    /// </summary>
    public const string SectionName = "PdfReport";

    /// <summary>
    /// 模板目录(相对程序基目录, 末尾保留分隔符)
    /// </summary>
    public string TemplatePath { get; set; } = "Reports/";

}

/// <summary>
/// 全局配置快照(对应 Java 侧 AppSetting)
/// </summary>
/// <remarks>
/// 处理器里要按 Java 的写法直接读 <c>AppSetting.PdfReportConfig.TemplatePath</c>, 所以保持静态快照, 由模块启动时灌入。
/// </remarks>
public static class AppSetting
{
    private static PdfReportConfig _pdfReportConfig = new();

    /// <summary>
    /// 报表配置
    /// </summary>
    public static PdfReportConfig PdfReportConfig => _pdfReportConfig;

    /// <summary>
    /// 从配置节装载
    /// </summary>
    /// <param name="configuration">应用配置</param>
    public static void Configure(IConfiguration? configuration)
    {
        if (configuration is null)
        {
            return;
        }

        IConfigurationSection section = configuration.GetSection(PdfReportConfig.SectionName);
        _pdfReportConfig = new PdfReportConfig
        {
            TemplatePath = section["TemplatePath"] ?? "Reports/",
        };
    }
}
