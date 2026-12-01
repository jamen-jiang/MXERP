namespace MXERP.Application.Common.Reports;

/// <summary>
/// .frx 报表模板渲染器: 对应 Java 侧 ReportGateway 的 exportFastReport
/// </summary>
public interface IFastReportRenderer
{
    /// <summary>
    /// 渲染模板并返回 FastReport 预编译结果(.fpx 字节流)
    /// </summary>
    /// <typeparam name="T">报表明细行类型(属性名必须与模板列名一致)</typeparam>
    /// <param name="templateName">模板名(不含 .frx)</param>
    /// <param name="data">报表明细</param>
    /// <returns>已定位到 0 的内存流</returns>
    MemoryStream Render<T>(string templateName, IReadOnlyCollection<T> data);

    /// <summary>
    /// 渲染模板并返回 FastReport 预编译结果(.fpx 字节流), 自定义模板异常文案
    /// </summary>
    /// <typeparam name="T">报表明细行类型(属性名必须与模板列名一致)</typeparam>
    /// <param name="templateName">模板名(不含 .frx)</param>
    /// <param name="data">报表明细</param>
    /// <param name="templateMissingMessage">模板不存在时的异常文案</param>
    /// <param name="templateLoadFailedPrefix">模板加载失败时的异常文案前缀</param>
    /// <returns>已定位到 0 的内存流</returns>
    MemoryStream Render<T>(string templateName, IReadOnlyCollection<T> data, string templateMissingMessage, string templateLoadFailedPrefix);
}
