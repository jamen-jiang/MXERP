using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.AspNetCore.ExceptionHandling;
using Snow.ExceptionHandling;
using Snow.Exceptions;
using Snow.Validation;
using Snow.Http;
using Snow.Json;

namespace MXERP.Web.ExceptionHandling;

/// <summary>
/// 异常信封适配中间件: 把 Snow 的异常转换结果适配成 MXERP 的 ApiDto 信封。
/// <para>异常分类、消息本地化、状态码解析全部复用 Snow 的 IExceptionToErrorInfoConverter 与
/// IHttpExceptionStatusCodeFinder, 这里只负责把 RemoteServiceErrorInfo.Message 放进 body.message,
/// 让前端继续按 body.status 走原有逻辑。</para>
/// <para>HTTP 状态码除 401 外保持 200; 401 保留给前端 tokenRefresher 触发刷新。</para>
/// <para>带 OperationResultAttribute 的 tracking 接口, 异常统一放进信封的 results,
/// 成功响应仍由 ApiDtoResultFilter 按普通成功信封返回。</para>
/// </summary>
public sealed class ApiDtoExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiDtoExceptionMiddleware> _logger;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="next">后续管道</param>
    /// <param name="logger">日志</param>
    public ApiDtoExceptionMiddleware(RequestDelegate next, ILogger<ApiDtoExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// 执行管道并适配异常响应
    /// </summary>
    /// <param name="context">HTTP 上下文</param>
    /// <param name="converter">Snow 异常转换器</param>
    /// <param name="statusCodeFinder">Snow 状态码解析器</param>
    /// <param name="serializer">Snow 的 JSON 序列化器(与其它 JSON 出口共用同一套约定)</param>
    public async Task InvokeAsync(
        HttpContext context,
        IExceptionToErrorInfoConverter converter,
        IHttpExceptionStatusCodeFinder statusCodeFinder,
        ISnowJsonSerializer serializer)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // 客户端主动断开, 不算业务异常
            throw;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(exception, "响应已开始写出, 无法翻译异常：{Message}", exception.Message);
                throw;
            }

            Exception actual = Unwrap(exception);
            RemoteServiceErrorInfo error = converter.Convert(actual);
            HttpStatusCode statusCode = statusCodeFinder.GetStatusCode(context, actual);
            int status = (int)statusCode;
            string message = string.IsNullOrWhiteSpace(error.Message) ? "系统异常" : error.Message;

            if (status >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "系统异常：{Message}", exception.Message);
            }

            bool isOperationResult = IsOperationResultEndpoint(context);
            string operationMessage = actual is BusinessException or SnowValidationException ? message : "系统异常";
            ApiDto<object> response = isOperationResult && status != StatusCodes.Status401Unauthorized
                ? new ApiDto<object>
                {
                    Status = StatusCodes.Status200OK,
                    Message = "成功",
                    Results = new List<OperationResultDto>
                    {
                        OperationResultDto.Failure(operationMessage),
                    },
                }
                : new ApiDto<object>
                {
                    Status = status,
                    Message = message,
                };

            context.Response.Clear();
            // 401 必须保留真状态码, 前端的 tokenRefresher 依赖它; 其余按 MXERP 契约回到 200 + body.status
            context.Response.StatusCode = status == StatusCodes.Status401Unauthorized
                ? StatusCodes.Status401Unauthorized
                : StatusCodes.Status200OK;
            context.Response.ContentType = "application/json; charset=utf-8";

            await context.Response.WriteAsync(serializer.Serialize(response), context.RequestAborted);
        }
    }

    private static bool IsOperationResultEndpoint(HttpContext context)
    {
        return context.GetEndpoint()?.Metadata.GetMetadata<OperationResultAttribute>() is not null;
    }

    private static Exception Unwrap(Exception exception)
    {
        Exception current = exception;

        // 代理/反射/聚合包装的异常要把里层翻出来, 否则业务异常会被当成系统异常
        while (true)
        {
            if (current is BusinessException or SnowValidationException)
            {
                return current;
            }

            Exception? inner = current switch
            {
                AggregateException aggregateException when aggregateException.InnerExceptions.Count == 1 => aggregateException.InnerExceptions[0],
                _ => current.InnerException,
            };

            if (inner is null)
            {
                return current;
            }

            current = inner;
        }
    }
}
