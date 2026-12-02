using Microsoft.AspNetCore.Http;
using MXERP.Common.Responses;
using Snow.Json;

namespace MXERP.Web.ExceptionHandling;

/// <summary>
/// 授权结果中间件: 把 403 翻译成 Java 契约的 200 + body.status。
/// <para>前端(alova)的 tokenRefresher 靠 <c>response.status === 401</c> 触发刷新令牌,
/// 所以未认证必须保留真 401, 不能包成 200 信封; 而"没权限"前端只弹提示, 走 body.status 更统一。</para>
/// <para>必须挂在 <c>UseAuthentication()</c> 之后、<c>UseAuthorization()</c> 之前:
/// 授权中间件是短路式的, 只有在外层才能看到它写下的状态码并改写。</para>
/// </summary>
public sealed class AuthorizationResponseMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="next">后续管道</param>
    public AuthorizationResponseMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// 执行管道并在授权拒绝时改写响应
    /// </summary>
    /// <param name="context">HTTP 上下文</param>
    /// <param name="serializer">Snow 的 JSON 序列化器(与其它 JSON 出口共用同一套约定)</param>
    public async Task InvokeAsync(HttpContext context, ISnowJsonSerializer serializer)
    {
        await _next(context);

        // 已经写出内容(或本来就是 200)就不要动它
        if (context.Response.HasStarted || context.Response.StatusCode != StatusCodes.Status403Forbidden)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "application/json; charset=utf-8";

        ApiDto<object> response = ApiDto.Error(StatusCodes.Status403Forbidden, "没有访问权限");
        await context.Response.WriteAsync(serializer.Serialize(response), context.RequestAborted);
    }
}
