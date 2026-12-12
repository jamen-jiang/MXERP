using System.Collections;
using ClosedXML.Report;
using Microsoft.Extensions.Options;
using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Config;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.Core.Reporting;

/// <summary>
/// Excel 报表渲染器: 用 ClosedXML.Report(XLTemplate) 渲染 MXERPOptions.ReportPath 下的 .xlsx 模板。
/// </summary>
[ScopedService]
public sealed class ExcelReportRenderer : IExcelReportRenderer
{
    private readonly MXERPOptions _options;

    public ExcelReportRenderer(IOptions<MXERPOptions> options)
    {
        _options = options.Value;
    }

    public byte[] Render(string templateName, object head)
    {
        return Render(templateName, head, null, null);
    }

    public byte[] Render(string templateName, object head, string? rangeName, IEnumerable? rows)
    {
        string filePath = ResolveTemplatePath(templateName);
        if (!File.Exists(filePath))
        {
            throw new UserFriendlyException($"{templateName} 模板不存在!");
        }

        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var template = new XLTemplate(stream);
            template.AddVariable(head);
            if (!string.IsNullOrEmpty(rangeName) && rows is not null)
            {
                template.AddVariable(rangeName, rows);
            }

            template.Generate();
            using var buffer = new MemoryStream();
            template.SaveAs(buffer);
            return buffer.ToArray();
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new UserFriendlyException($"{templateName} 模板渲染失败: {exception.Message}");
        }
    }

    private string ResolveTemplatePath(string templateName)
    {
        string templatePath = _options.ReportPath;
        string fileName = templateName + ".xlsx";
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
