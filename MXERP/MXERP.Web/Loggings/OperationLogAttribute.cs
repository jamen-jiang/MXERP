using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MXERP.Web.Loggings;

/// <summary>
/// 操作日志(对应 Java 的 @OperationLog)
/// <para>日志无条件写入, <see cref="Value"/> 只控制是否记录返回数据。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class OperationLogAttribute : Attribute, IAsyncActionFilter, IOrderedFilter
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="value">是否记录返回数据, 默认 true</param>
    public OperationLogAttribute(bool value = true)
    {
        Value = value;
    }

    /// <summary>
    /// 是否记录返回数据
    /// </summary>
    public bool Value { get; }

    /// <inheritdoc />
    public int Order => -2000;

    /// <inheritdoc />
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        HttpContext httpContext = context.HttpContext;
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
            await RequestLogHelper.WriteOperationLogAsync(
                httpContext,
                context.ActionArguments,
                result,
                error,
                Value,
                startedOn,
                startedAt);
        }
    }
}
