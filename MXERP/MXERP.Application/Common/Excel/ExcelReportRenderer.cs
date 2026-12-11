using System.Collections;
using ClosedXML.Report;
using Microsoft.Extensions.Options;
using MXERP.Application.Config;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 报表渲染器: 用 ClosedXML.Report(XLTemplate) 渲染 MXERPOptions.ReportPath 下的 .xlsx 模板
/// </summary>
/// <remarks>
/// 对应 Java 侧 <c>ReportGateway.exportExcelReport(ExcelReportRequest.of(map, template))</c>:
/// 模板里的 <c>{{属性名}}</c> 取对象属性, <c>{{item.属性名}}</c> 取明细集合成员, <c>{{index+1}}</c> 取行号。
/// </remarks>
[ScopedService]
public sealed class ExcelReportRenderer
{
    private readonly MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options">业务配置</param>
    public ExcelReportRenderer(IOptions<MXERPOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>
    /// 渲染单条报表(无明细集合)
    /// </summary>
    /// <param name="templateName">模板名(不含 .xlsx)</param>
    /// <param name="head">表头对象</param>
    /// <returns>xlsx 字节</returns>
    public byte[] Render(string templateName, object head)
    {
        return Render(templateName, head, null, null);
    }

    /// <summary>
    /// 渲染带明细集合的报表
    /// </summary>
    /// <param name="templateName">模板名(不含 .xlsx)</param>
    /// <param name="head">表头对象</param>
    /// <param name="rangeName">模板里明细区域的变量名(item)</param>
    /// <param name="rows">明细集合</param>
    /// <returns>xlsx 字节</returns>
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

    /// <summary>
    /// 定位模板文件
    /// </summary>
    /// <param name="templateName">模板名(不含 .xlsx)</param>
    /// <returns>首个存在的路径, 都不存在时返回首选路径</returns>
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
