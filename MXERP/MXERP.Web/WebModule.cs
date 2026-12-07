using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MXERP.Web.ExceptionHandling;
using Snow.Json;
using Snow.Modules;
using System.Text.Json;

namespace MXERP.Web;

/// <summary>
/// Web 层模块: 统一响应由 Snow ApiResultFilter 负责, JSON 命名策略与控制器登记在此配置。
/// <para>异常由管道最外层的 Snow ExceptionHandlingMiddleware 负责, 授权失败由 ApiResultAuthorizationMiddlewareResultHandler 输出 ApiResult。</para>
/// <para>Snow 0.1.0 的 SnowAspNetCoreModule 只做 AddMvcCore, 不扫描控制器, 这里显式登记本程序集。</para>
/// </summary>
public sealed class WebModule : SnowModule
{
    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 前端按 camelCase 属性名读取 data.status / data.message, 必须显式配置命名策略。
        // Snow 的 AddSnowJson 只配了转换器, 没有命名策略。
        context.Services.Configure<JsonOptions>(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        });

        // 日期时间统一输出 "yyyy-MM-dd HH:mm:ss", 不再吐 2025-04-10T15:02:27.66 这种 ISO 串。
        // Snow 的 SnowDateTimeConverter 会给每个 DateTime / DateTime? 属性挂 CustomConverter, 输出格式取 SnowJsonOptions.OutputDateTimeFormat。
        context.Services.Configure<SnowJsonOptions>(options =>
        {
            options.OutputDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        });

        // Snow 0.1.0 不再自动扫描控制器: 显式登记本程序集并启用控制器(WebApplication 端点映射见宿主模块)。
        context.Services.AddControllers().AddApplicationPart(typeof(WebModule).Assembly);

        // 403 也用 Snow ApiResult 输出; 401 交给默认处理器, 保持真 401 让前端 tokenRefresher 能触发刷新。
        context.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiResultAuthorizationMiddlewareResultHandler>();
    }
}
