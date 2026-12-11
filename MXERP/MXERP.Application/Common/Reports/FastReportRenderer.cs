using FastReport;
using Microsoft.Extensions.Options;
using MXERP.Application.Config;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.Common.Reports;

/// <summary>
/// FastReport 开源版渲染器
/// </summary>
/// <remarks>
/// <para>模板从 <c>AppContext.BaseDirectory + MXERPOptions.ReportPath</c> 读取(宿主项目把 wwwroot/Reports 复制到输出目录),
/// 另外兜底查当前工作目录, 方便 dotnet run 直接跑。</para>
/// <para>RegisterData 必须传强类型集合: FastReport 用元素类型反射建列, 传 List&lt;object&gt; 会一列都建不出来。</para>
/// </remarks>
[ScopedService]
public sealed class FastReportRenderer : IFastReportRenderer
{
    private const string ReportAlias = "Bills";

    private readonly MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options">业务配置</param>
    public FastReportRenderer(IOptions<MXERPOptions> options)
    {
        _options = options.Value;
    }

    /// <inheritdoc />
    public MemoryStream Render<T>(string templateName, IReadOnlyCollection<T> data)
    {
        return Render(templateName, data, "捡料单模板不存在!", "捡料单模板加载失败: ");
    }

    /// <inheritdoc />
    public MemoryStream Render<T>(string templateName, IReadOnlyCollection<T> data, string templateMissingMessage, string templateLoadFailedPrefix)
    {
        string filePath = ResolveTemplatePath(templateName);
        if (!File.Exists(filePath))
        {
            throw new UserFriendlyException(templateMissingMessage);
        }

        List<T> rows = data as List<T> ?? data.ToList();
        var report = new Report();
        try
        {
            report.Load(filePath);
            report.RegisterData(rows, ReportAlias);
            report.Prepare();
            var stream = new MemoryStream();
            report.SavePrepared(stream);
            stream.Position = 0;
            return stream;
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new UserFriendlyException($"{templateLoadFailedPrefix}{exception.Message}");
        }
    }

    /// <summary>
    /// 定位模板文件
    /// </summary>
    /// <param name="templateName">模板名(不含 .frx)</param>
    /// <returns>首个存在的路径, 都不存在时返回首选路径</returns>
    private string ResolveTemplatePath(string templateName)
    {
        string templatePath = _options.ReportPath;
        string fileName = templateName + ".frx";
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, templatePath, fileName),
            Path.Combine(Directory.GetCurrentDirectory(), templatePath, fileName),
        ];

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return candidates[0];
    }
}
