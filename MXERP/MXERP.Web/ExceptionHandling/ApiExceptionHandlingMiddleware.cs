using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Validation;

namespace MXERP.Web.ExceptionHandling;

/// <summary>
/// 异常兜底中间件: 与 Java 侧 GlobalExceptionHandler 对齐 —— HTTP 状态码恒为 200, 错误语义放在 body.status。
/// <para>必须挂在管道最外层(在 UseSnowExceptionHandling 之前): MVC 异常过滤器在本项目里实测接管不到,
/// 异常会一路冒到 Snow 的异常中间件并被换成它自己的 error 信封; 中间件在最外层才能保证契约。</para>
/// </summary>
public sealed class ApiExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
        // 中文提示不要转成 \uXXXX 转义, 与 MVC 的默认输出保持一致
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="next">后续管道</param>
    /// <param name="logger">日志</param>
    public ApiExceptionHandlingMiddleware(RequestDelegate next, ILogger<ApiExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// 执行管道并兜住异常
    /// </summary>
    /// <param name="context">HTTP 上下文</param>
    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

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

            IApiDto response = Translate(exception);

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status200OK;
            context.Response.ContentType = "application/json; charset=utf-8";

            await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions), context.RequestAborted);
        }
    }

    private IApiDto Translate(Exception exception)
    {
        Exception actual = Unwrap(exception);

        return actual switch
        {
            ApiException apiException => ApiDto.Error(apiException.Code, apiException.Message),
            // UserFriendlyException 继承 BusinessException, 会落到这一支; 两者都按应用程序错误(98)返回, 由前端弹提示。
            BusinessException businessException => ApiDto.Error(ApiStatus.AppError, businessException.Message),
            // 参数校验失败也是可展示的业务错误
            SnowValidationException validationException => ApiDto.Error(ApiStatus.AppError, validationException.Message),
            _ => HandleUnexpected(actual),
        };
    }

    private IApiDto HandleUnexpected(Exception exception)
    {
        _logger.LogError(exception, "系统异常：{Message}", exception.Message);

        return ApiDto.Error(ApiStatus.Exception, "系统异常");
    }

    private static Exception Unwrap(Exception exception)
    {
        Exception current = exception;

        // 代理/反射/聚合包装的异常要把里层翻出来, 否则业务异常会被当成系统异常
        while (true)
        {
            if (current is ApiException or BusinessException or SnowValidationException)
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
