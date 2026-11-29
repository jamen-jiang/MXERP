using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;

namespace MXERP.Web.Filters;

/// <summary>
/// 动作级缓存失效: 对应 Java 侧控制器上的 @CacheEvict(value = ..., allEntries = true)
/// <para>动作成功返回后删键; 抛异常时不删 —— 事务回滚了, 缓存里的旧数据仍然有效。</para>
/// <para>allEntries 语义: 这里一个键就是一份完整结果(全量列表/单条), 删键即整体失效。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class CacheEvictAttribute : ActionFilterAttribute
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="key">缓存键</param>
    public CacheEvictAttribute(string key)
    {
        Key = key;
    }

    /// <summary>
    /// 缓存键
    /// </summary>
    public string Key { get; }

    /// <inheritdoc />
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        ActionExecutedContext executed = await next();

        if (executed.Exception is not null && !executed.ExceptionHandled)
        {
            return;
        }

        IDistributedCache cache = context.HttpContext.RequestServices.GetRequiredService<IDistributedCache>();

        await cache.RemoveAsync(CacheableAttribute.NormalizeKey(Key), context.HttpContext.RequestAborted);
    }
}
