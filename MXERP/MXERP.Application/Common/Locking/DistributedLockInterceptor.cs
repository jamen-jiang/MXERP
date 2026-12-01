using Microsoft.Extensions.DependencyInjection;
using Snow.DependencyInjection;
using Snow.DistributedLocking;
using Snow.DynamicProxy;
using Snow.Exceptions;
using Snow.Uow;

namespace MXERP.Application.Common.Locking;

/// <summary>
/// 执行 <see cref="DistributedLockAttribute"/> 声明的分布式锁
/// <para>释放时机对齐 Java 侧 <c>DistributedLockExecutorImpl</c>: 当前有活动工作单元时把释放挂到
/// <see cref="IUnitOfWork.OnCompleted"/> / <see cref="IUnitOfWork.OnRollback"/> 上, 等事务提交或回滚之后才放锁;
/// 没有工作单元时方法一返回就放。否则锁会在事务提交之前释放, 别的线程能读到未提交的数据。</para>
/// <para>Snow 的分布式锁不可重入(Redis 锁与进程内 KeyedLock 都是), 所以这里用 <see cref="AsyncLocal{T}"/>
/// 记一条调用链上已持有的键, 同一条链重复加同一个键直接放行, 避免自己等自己。</para>
/// </summary>
[TransientService]
public sealed class DistributedLockInterceptor : SnowInterceptor
{
    private static readonly AsyncLocal<HashSet<string>?> HeldKeys = new();

    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 构造
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    public DistributedLockInterceptor(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    public override async Task InterceptAsync(ISnowMethodInvocation invocation)
    {
        DistributedLockAttribute? attribute = DistributedLockAttribute.GetAttributeOrNull(invocation.Method);

        if (attribute is null)
        {
            await invocation.ProceedAsync();
            return;
        }

        string key = attribute.BuildKey(invocation);

        HashSet<string> held = HeldKeys.Value ??= new HashSet<string>(StringComparer.Ordinal);

        // 同一条调用链已经持有该键: 直接放行, 由最外层那次负责释放
        if (!held.Add(key))
        {
            await invocation.ProceedAsync();
            return;
        }

        IDistributedLockHandle? handle = null;
        int released = 0;
        bool deferred = false;

        // 释放与"从已持有集合里摘掉"必须同生共死: 延迟释放时锁还握在手里,
        // 这条链后面再要同一个键就得继续放行; 一旦提前摘掉, 后面那次就会去抢自己已经持有的锁, 自己等自己。
        async Task ReleaseAsync()
        {
            if (Interlocked.Exchange(ref released, 1) != 0)
            {
                return;
            }

            held.Remove(key);

            if (handle is not null)
            {
                await handle.DisposeAsync();
            }
        }

        try
        {
            CancellationToken cancellationToken = invocation.GetCancellationToken();

            IDistributedLock distributedLock = _serviceProvider.GetRequiredService<IDistributedLock>();

            handle = await distributedLock.TryAcquireAsync(key, attribute.LockTimeout, cancellationToken);

            if (handle is null)
            {
                throw new UserFriendlyException($"获取分布式锁失败: {key}");
            }

            IUnitOfWork? unitOfWork = _serviceProvider.GetService<IUnitOfWorkManager>()?.Current;

            deferred = unitOfWork is { IsActive: true };

            if (deferred)
            {
                // 事务提交/回滚之后才放锁
                unitOfWork!.OnCompleted(ReleaseAsync);
                unitOfWork.OnRollback(_ => ReleaseAsync());
            }

            await invocation.ProceedAsync();
        }
        finally
        {
            if (!deferred)
            {
                await ReleaseAsync();
            }
        }
    }
}
