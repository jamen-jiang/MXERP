namespace MXERP.Application.Common.Templates;

/// <summary>
/// 模板渲染器(邮件正文等): 对应 Java 侧 common/port/template/TemplateRenderer
/// </summary>
public interface IEmailTemplateRenderer
{
    /// <summary>
    /// 渲染模板
    /// </summary>
    /// <param name="template">模板文本(可空)</param>
    /// <param name="variables">模板变量</param>
    /// <returns>渲染结果, 模板为空时返回空串</returns>
    string Render(string? template, IReadOnlyDictionary<string, object?> variables);
}
