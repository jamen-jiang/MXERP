using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MXERP.Domain.ExternalOrderLogs;
using Snow.Security.Claims;

namespace MXERP.Loggings;

/// <summary>
/// 外部订单日志(对应 Java 的 @ExternalOrderLog)
/// <para>请求没有登录身份时, 临时切换成自动接单用户后再采集, 采集完成立即还原。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ExternalOrderLogAttribute : Attribute, IAsyncActionFilter, IAsyncResourceFilter, IOrderedFilter
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="value">外部订单类型</param>
    public ExternalOrderLogAttribute(ExternalOrderLogTypeEnum value)
    {
        Value = value;
    }

    /// <summary>
    /// 外部订单类型
    /// </summary>
    public ExternalOrderLogTypeEnum Value { get; }

    /// <inheritdoc />
    public int Order => -2100;

    /// <inheritdoc />
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        try
        {
            context.HttpContext.Items[RequestLogHelper.RequestParametersItemKey] =
                await context.HttpContext.GetRequestParametersStringAsync();
        }
        catch
        {
            context.HttpContext.Items[RequestLogHelper.RequestParametersItemKey] = string.Empty;
        }

        await next();
    }

    /// <inheritdoc />
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        HttpContext httpContext = context.HttpContext;
        IReadOnlyCollection<Claim>? autoOrderClaims = await RequestLogHelper.GetAutoOrderUserClaimsAsync(httpContext);

        // Change 必须在当前过滤器的执行上下文里同步调用。
        // 留在 await 查询用户的 async helper 内, AsyncLocal 的身份不会流回这里, 后续业务和日志仍会看到匿名用户。
        IDisposable? identity = autoOrderClaims is null
            ? null
            : httpContext.RequestServices.GetRequiredService<ICurrentPrincipalAccessor>().Change(autoOrderClaims);
        DateTime startedOn = DateTime.Now;
        long startedAt = Environment.TickCount64;
        object? result = null;
        Exception? error = null;

        try
        {
            ActionExecutedContext executedContext = await next();
            error = executedContext.Exception;
            result = RequestLogHelper.ResolveResult(executedContext.Result);
        }
        catch (Exception exception)
        {
            error = exception;
            throw;
        }
        finally
        {
            try
            {
                await RequestLogHelper.WriteExternalOrderLogAsync(
                    httpContext,
                    Value,
                    await RequestLogHelper.GetRequestParametersAsync(httpContext),
                    result,
                    error,
                    startedOn,
                    startedAt);
            }
            finally
            {
                identity?.Dispose();
            }
        }
    }
}
