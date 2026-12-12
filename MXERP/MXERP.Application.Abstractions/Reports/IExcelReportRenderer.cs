using System.Collections;

namespace MXERP.Application.Abstractions.Reports;

/// <summary>
/// Excel 报表渲染端口: 按模板把头对象与可选明细集合渲染为 xlsx 字节。
/// </summary>
public interface IExcelReportRenderer
{
    /// <summary>
    /// 渲染无明细集合的报表。
    /// </summary>
    byte[] Render(string templateName, object head);

    /// <summary>
    /// 渲染带可选明细集合的报表。
    /// </summary>
    byte[] Render(string templateName, object head, string? rangeName, IEnumerable? rows);
}
