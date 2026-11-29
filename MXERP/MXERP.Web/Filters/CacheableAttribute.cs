using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace MXERP.Web.Filters;

/// <summary>
/// 动作级缓存: 对应 Java 侧控制器上的 @Cacheable
/// <para>命中直接短路, 不进动作; 未命中则执行动作并把返回值写回缓存。</para>
/// <para>写回时机在动作执行之后、结果过滤器之前: 此时 <c>context.Result</c> 里是动作的原始返回值
/// (还没被 <c>ApiDtoResultFilter</c> 包成信封), 缓存里存的就是干净的 data, 命中时由结果过滤器统一补信封。</para>
/// <para>不用 Snow 的强类型 IDistributedCache&lt;T&gt;: 这里缓存的是任意返回值, 只需要 BCL 的字节缓存接口。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class CacheableAttribute : ActionFilterAttribute
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="key">缓存键</param>
    public CacheableAttribute(string key)
    {
        Key = key;
    }

    /// <summary>
    /// 缓存键
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// 过期时间: 与 Java 侧 @Cacheable 的默认一致, 1 小时
    /// </summary>
    public TimeSpan Expiration { get; set; } = TimeSpan.FromMinutes(60);

    /// <inheritdoc />
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        IDistributedCache cache = context.HttpContext.RequestServices.GetRequiredService<IDistributedCache>();
        string cacheKey = NormalizeKey(Key);

        byte[]? cached = await cache.GetAsync(cacheKey, context.HttpContext.RequestAborted);

        if (cached is not null)
        {
            context.Result = new ObjectResult(JsonSerializer.Deserialize<object>(cached, SerializerOptions));

            return;
        }

        ActionExecutedContext executed = await next();

        if (executed.Exception is not null && !executed.ExceptionHandled)
        {
            return;
        }

        object? value = executed.Result switch
        {
            ObjectResult objectResult => objectResult.Value,
            JsonResult jsonResult => jsonResult.Value,
            _ => null,
        };

        if (value is null)
        {
            return;
        }

        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(value, value.GetType(), SerializerOptions);

        await cache.SetAsync(
            cacheKey,
            payload,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = Expiration },
            context.HttpContext.RequestAborted
        );
    }

    /// <summary>
    /// 归一化缓存键: Snow 的键统一带 <c>c:</c> 前缀, 这里跟着走, 避免与强类型缓存撞键
    /// </summary>
    internal static string NormalizeKey(string key)
    {
        return key.StartsWith(CacheKeyPrefix, StringComparison.Ordinal) ? key : CacheKeyPrefix + key;
    }

    internal const string CacheKeyPrefix = "c:";
}
