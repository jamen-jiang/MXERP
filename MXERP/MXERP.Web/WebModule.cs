using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MXERP.Web.ExceptionHandling;
using Snow.Json;
using Snow.Modules;
using Snow.Timing;

namespace MXERP.Web;

/// <summary>
/// Web 层模块: 统一响应由 Snow ApiResultFilter 负责, JSON 命名策略在此配置。
/// <para>异常由管道最外层的 Snow ExceptionHandlingMiddleware 负责, 授权失败由 ApiResultAuthorizationMiddlewareResultHandler 输出 ApiResult。</para>
/// <para>MVC 服务(AddControllers + Snow JSON 约定 + 校验失败统一信封)由 SnowAspNetCoreModule 注册, 模块程序集由框架在启动期自动登记;
/// 这里不再调用 AddControllers / AddApplicationPart, 宿主只负责 MapControllers。</para>
/// </summary>
public sealed class WebModule : SnowModule
{
    /// <inheritdoc />
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        // 应用统一使用本地时间，Snow 的模型绑定与 JSON 转换器按此基准自动归一化日期时间。
        Configure<SnowClockOptions>(options =>
        {
            options.Kind = DateTimeKind.Local;
        });

        // 前端按 camelCase 属性名读取 data.status / data.message, 必须显式配置命名策略。
        // Snow 的 AddSnowJson 只配了转换器, 没有命名策略。
        // 注意: 这里只配 PropertyNamingPolicy, 不配 DictionaryKeyPolicy —— 字典键是业务属性 Code
        // (如 SPH/CYL/SAG/CThk), 前端按原值取列, 一旦套上 CamelCase 就会变成 sph/cyl 导致取值全部落空。
        Configure<JsonOptions>(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        // 日期时间统一输出 "yyyy-MM-dd HH:mm:ss", 不再吐 2025-04-10T15:02:27.66 这种 ISO 串。
        // Snow 的 SnowDateTimeConverter 会给每个 DateTime / DateTime? 属性挂 CustomConverter, 输出格式取 SnowJsonOptions.OutputDateTimeFormat。
        Configure<SnowJsonOptions>(options =>
        {
            options.OutputDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        });
    }

    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 403 也用 Snow ApiResult 输出; 401 交给默认处理器, 保持真 401 让前端 tokenRefresher 能触发刷新。
        context.Services.AddSingleton<
            IAuthorizationMiddlewareResultHandler,
            ApiResultAuthorizationMiddlewareResultHandler
        >();
    }
}
