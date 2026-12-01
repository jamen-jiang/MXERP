using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using MXERP.Domain.ExternalOrderLogs;

namespace MXERP.Web.Loggings;

/// <summary>
/// 外部订单日志(对应 Java 的 @ExternalOrderLog)
/// <para>请求没有登录身份时, 临时切换成自动接单用户后再采集, 采集完成立即还原。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ExternalOrderLogAttribute : Attribute, IAsyncActionFilter, IOrderedFilter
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
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        HttpContext httpContext = context.HttpContext;
        IDisposable? identity = await RequestLogHelper.SwitchToAutoOrderUserAsync(httpContext);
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
                    context.ActionArguments,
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
