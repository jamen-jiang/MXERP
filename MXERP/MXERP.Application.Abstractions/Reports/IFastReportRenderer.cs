namespace MXERP.Application.Abstractions.Reports;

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
}
