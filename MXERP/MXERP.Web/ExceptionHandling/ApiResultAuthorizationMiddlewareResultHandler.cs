using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Snow.Application.Dtos;
using Snow.Json;

namespace MXERP.Web.ExceptionHandling;

/// <summary>
/// 授权结果处理器: 把 403 输出为 Snow ApiResult, 其它结果交给默认处理器。
/// </summary>
public sealed class ApiResultAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private static readonly AuthorizationMiddlewareResultHandler DefaultHandler = new();

    private readonly IJsonSerializer _jsonSerializer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="jsonSerializer">Snow JSON 序列化器</param>
    public ApiResultAuthorizationMiddlewareResultHandler(IJsonSerializer jsonSerializer)
    {
        _jsonSerializer = jsonSerializer;
    }

    /// <inheritdoc />
    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json; charset=utf-8";

            var payload = new ApiResult<object?>()
            {
                Status = StatusCodes.Status403Forbidden,
                Message = "没有访问权限",
                TraceId = context.TraceIdentifier,
            };

            await context.Response.WriteAsync(_jsonSerializer.Serialize(payload), context.RequestAborted);
            return;
        }

        await DefaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
