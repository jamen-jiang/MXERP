using MXERP.Application.Abstractions.Locking;
using Snow.DependencyInjection;
using Snow.DynamicProxy;

namespace MXERP.Infrastructure.Core.Locking;

/// <summary>
/// 执行 <see cref="DistributedLockAttribute"/> 声明的分布式锁
/// <para>把方法体包进 <see cref="IDistributedLockManager.ExecuteAsync"/>: 释放时机与可重入都由管理器负责,
/// 与 Java 侧 <c>DistributedLockExecutor.execute(key, action)</c> 同形。</para>
/// <para>命令上的特性锁与事件处理器里的手动锁共用同一个管理器、同一本持有记录,
/// 所以同一条链上重复要同一个键只加计数, 不会自己等自己。</para>
/// </summary>
[TransientService]
public sealed class DistributedLockInterceptor : ISnowInterceptor
{
    private readonly IDistributedLockManager _distributedLockManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="distributedLockManager">分布式锁管理器</param>
    public DistributedLockInterceptor(IDistributedLockManager distributedLockManager)
    {
        _distributedLockManager = distributedLockManager;
    }

    /// <inheritdoc />
    public async Task InterceptAsync(ISnowMethodInvocation invocation)
    {
        DistributedLockAttribute? attribute = DistributedLockAttribute.GetAttributeOrNull(invocation.Method);

        if (attribute is null)
        {
            await invocation.ProceedAsync();
            return;
        }

        await _distributedLockManager.ExecuteAsync(
            attribute.BuildKey(invocation),
            invocation.ProceedAsync,
            attribute.LockTimeout,
            CancellationToken.None);
    }
}
