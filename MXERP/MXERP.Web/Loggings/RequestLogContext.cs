using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace MXERP.Web.Loggings;

/// <summary>
/// 请求上下文信息(对应 Java 的 HttpContext 值对象)
/// </summary>
/// <param name="TraceId">链路Id</param>
/// <param name="ApiModule">接口模块(控制器标签, 缺失时取控制器名)</param>
/// <param name="ApiName">接口名称(端点摘要, 缺失时取方法名)</param>
/// <param name="ApiUrl">接口地址(不含查询串)</param>
/// <param name="ApiMethod">接口提交方法(小写)</param>
/// <param name="Ip">客户端 IP</param>
/// <param name="UserAgent">客户端 UserAgent</param>
/// <param name="Browser">浏览器</param>
/// <param name="Os">操作系统</param>
internal sealed record RequestLogContext(
    string TraceId,
    string ApiModule,
    string ApiName,
    string ApiUrl,
    string ApiMethod,
    string Ip,
    string? UserAgent,
    string? Browser,
    string? Os)
{
    /// <summary>
    /// 从当前请求构建
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>请求上下文信息</returns>
    public static RequestLogContext Create(HttpContext httpContext)
    {
        Endpoint? endpoint = httpContext.GetEndpoint();
        ITagsMetadata? tags = endpoint?.Metadata.GetMetadata<ITagsMetadata>();
        IEndpointSummaryMetadata? summary = endpoint?.Metadata.GetMetadata<IEndpointSummaryMetadata>();
        ControllerActionDescriptor? action = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

        string apiModule = tags is not null && tags.Tags.Count > 0
            ? tags.Tags[0] ?? string.Empty
            : action?.ControllerName ?? string.Empty;
        string apiName = string.IsNullOrWhiteSpace(summary?.Summary)
            ? action?.ActionName ?? string.Empty
            : summary!.Summary;

        string userAgent = httpContext.Request.Headers.UserAgent.ToString();
        (string? browser, string? os) = UserAgentHelper.Parse(userAgent);

        return new RequestLogContext(
            httpContext.TraceIdentifier,
            apiModule,
            apiName,
            httpContext.Request.Path.Value ?? string.Empty,
            httpContext.Request.Method.ToLowerInvariant(),
            RequestLogHelper.GetClientIp(httpContext),
            string.IsNullOrWhiteSpace(userAgent) ? null : userAgent,
            browser,
            os);
    }
}
