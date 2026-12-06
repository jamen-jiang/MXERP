using Scriban;
using Scriban.Runtime;
using Scriban.Syntax;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.Common.Templates;

/// <summary>
/// 邮件模板渲染器(对应 Java 侧 ThymeleafTemplateRenderer, .NET 用 Scriban 实现)
/// </summary>
/// <remarks>
/// <para>模板语法是 Scriban(https://github.com/scriban/scriban), 常用写法:</para>
/// <list type="bullet">
/// <item><c>{{ organizationName }}</c>: 输出变量</item>
/// <item><c>{{ for item in details }}{{ item.Number }}{{ end }}</c>: 循环</item>
/// <item><c>{{ if userName }}...{{ end }}</c>: 条件</item>
/// <item><c>{{ value | html.escape }}</c>: 用户输入的内容按需做 HTML 转义(Scriban 默认不转义)</item>
/// </list>
/// <para>变量名与 C# 对象成员名逐字一致(不做 PascalCase 到 snake_case 的改名), 所以实体属性直接写 <c>item.Number</c>。</para>
/// </remarks>
[Dependency(ServiceLifetime.Singleton)]
public sealed class EmailTemplateRenderer : IEmailTemplateRenderer
{
    /// <summary>
    /// 单次渲染允许的最大循环次数, 防御模板写出死循环
    /// </summary>
    private const int LoopLimit = 500;

    /// <summary>
    /// 单次渲染允许的最大递归深度
    /// </summary>
    private const int RecursiveLimit = 4;

    /// <inheritdoc />
    public string Render(string? template, IReadOnlyDictionary<string, object?> variables)
    {
        if (string.IsNullOrWhiteSpace(template))
        {
            return string.Empty;
        }

        Template parsed = Template.Parse(template);
        if (parsed.HasErrors)
        {
            throw new UserFriendlyException("邮件模板语法错误: " + string.Join("; ", parsed.Messages.Select(x => x.Message)));
        }

        ScriptObject model = new();
        foreach (KeyValuePair<string, object?> pair in variables)
        {
            model[pair.Key] = pair.Value;
        }

        TemplateContext context = new()
        {
            LoopLimit = LoopLimit,
            RecursiveLimit = RecursiveLimit,
        };

        // 默认的成员改名规则会把 PascalCase 属性改成 snake_case, 这里保持原样, 模板里直接写实体属性名
        context.MemberRenamer = static member => member.Name;

        context.PushGlobal(model);

        try
        {
            return parsed.Render(context);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("邮件模板渲染失败: " + exception.Message);
        }
    }
}
