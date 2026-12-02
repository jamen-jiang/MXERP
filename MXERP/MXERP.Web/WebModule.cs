using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MXERP.Web.Responses;
using Snow.AspNetCore.Mvc.ExceptionHandling;
using Snow.Json;
using Snow.Modularity;
using System.Text.Json;

namespace MXERP.Web;

/// <summary>
/// Web 层模块: 统一响应包装、JSON 命名策略、摘掉 Snow 的异常过滤器。
/// <para>异常翻译由管道最外层的 <c>ApiDtoExceptionMiddleware</c> 负责。Snow 的 SnowExceptionFilter 一旦在
/// MVC 内接管异常, 就会把响应改成 500 + {error:{...}} 并置 ExceptionHandled, 外层中间件根本看不到异常,
/// 所以必须把它从全局过滤器里摘掉。</para>
/// <para>摘除必须放在 <c>PostConfigure</c>: Snow 的 MvcOptions 配置由它自己的模块登记, 模块加载顺序不保证在我们之前,
/// 用 <c>Configure</c> 可能先跑一遍然后被 Snow 重新加回来。PostConfigure 一定在所有 Configure 之后执行。</para>
/// <para>控制器由 Snow 的 MVC 模块自动扫描本程序集登记为 ApplicationPart, 不需要额外 AddApplicationPart。</para>
/// </summary>
public sealed class WebModule : SnowModule
{
    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 前端(alova)直接读 data.status / data.message, 是大小写敏感的, 必须显式 camelCase。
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

        context.Services.PostConfigure<MvcOptions>(options =>
        {
            // 摘掉 Snow 的异常过滤器: 让异常冒到管道最外层, 由 ApiDtoExceptionMiddleware 适配成 ApiDto 信封。
            options.Filters.RemoveAll(filter =>
                filter is ServiceFilterAttribute serviceFilter && serviceFilter.ServiceType == typeof(SnowExceptionFilter));

            // 结果包装: 把控制器返回值包成 ApiDto 信封。
            // 顺序写在注册参数上才生效(MvcOptions 的过滤器排序看注册 order, 不看实例上的 IOrderedFilter.Order)。
            options.Filters.Add<ApiDtoResultFilter>(-3000);
        });
    }
}
