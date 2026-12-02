using Snow.DependencyInjection;
using Snow.DistributedLocking;
using Snow.Exceptions;
using Snow.Uow;

namespace MXERP.Application.Common.Locking;

/// <summary>
/// 分布式锁管理器(对应 Java 侧 <c>DistributedLockExecutor</c>)
/// <para>把业务包成委托传进来, 锁在委托返回后释放: 有活动工作单元时挂到
/// <see cref="IUnitOfWork.OnCompleted"/> / <see cref="IUnitOfWork.OnRollback"/>, 等事务提交或回滚之后再放;
/// 没有工作单元时委托返回即放 —— 与 Java 侧 <c>DistributedLockExecutorImpl.execute</c> 完全一致。</para>
/// <para>可重入: 同一条链重复要同一个键只加计数, 不重复抢锁(对应 Redisson <c>RLock</c> 的同线程重入计数),
/// 最外层那次负责真正释放。记账优先挂工作单元 —— 命令与它触发的事件处理器共用同一个工作单元对象,
/// 因此跨事件边界仍然看得到; 没有工作单元时记在执行流上(<see cref="AsyncLocal{T}"/>)。</para>
/// </summary>
[SingletonService]
public sealed class DistributedLockManager
{
    private readonly IDistributedLock _distributedLock;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    /// <summary>
    /// 没有工作单元时沿执行流传递的持有记录
    /// </summary>
    private readonly AsyncLocal<Ledger?> _current = new();

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="distributedLock">分布式锁</param>
    /// <param name="unitOfWorkManager">工作单元管理器</param>
    public DistributedLockManager(IDistributedLock distributedLock, IUnitOfWorkManager unitOfWorkManager)
    {
        _distributedLock = distributedLock ?? throw new ArgumentNullException(nameof(distributedLock));
        _unitOfWorkManager = unitOfWorkManager ?? throw new ArgumentNullException(nameof(unitOfWorkManager));
    }

    /// <summary>
    /// 持有指定键的锁执行委托
    /// </summary>
    /// <param name="key">锁键, 如 <c>BulkOrderItem:3</c></param>
    /// <param name="action">业务逻辑</param>
    /// <param name="timeout">等锁上限; 默认一直等到拿到或取消(与 Java 的 <c>lockInterruptibly()</c> 一致)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    /// <exception cref="UserFriendlyException">抢锁失败</exception>
    public async Task ExecuteAsync(
        string key,
        Func<Task> action,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        IUnitOfWork? unitOfWork = _unitOfWorkManager.Current is { IsActive: true } current ? current : null;

        Ledger ledger = unitOfWork is not null
            ? unitOfWork.GetOrAddApi(static () => new Ledger())
            : _current.Value ??= new Ledger();

        // 1. 已经持有该键: 只加计数, 由最外层那次负责释放(对应 RLock 的可重入计数)
        if (ledger.Contains(key))
        {
            ledger.Enter(key, null);
        }
        else
        {
            // 2. 没持有: 抢锁; 抢不到直接抛, 不进 try, 也就不会误放外层还握着的锁
            IDistributedLockHandle handle = await _distributedLock
                .TryAcquireAsync(key, timeout ?? Timeout.InfiniteTimeSpan, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new UserFriendlyException("获取分布式锁失败: " + key);

            ledger.Enter(key, handle);

            if (unitOfWork is not null)
            {
                // 事务提交/回滚之后才放锁, 与 Java 的 afterCompletion 一致
                unitOfWork.OnCompleted(ledger.ReleaseAsync);
                unitOfWork.OnRollback(_ => ledger.ReleaseAsync());
            }
        }

        try
        {
            await action().ConfigureAwait(false);
        }
        finally
        {
            // 3. 计数归零: 有事务时交给事务回调放, 没事务时这里放
            if (ledger.Exit(key) == 0 && unitOfWork is null)
            {
                await ledger.ReleaseAsync().ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// 一条执行流(或一个工作单元)上的持有记录
    /// </summary>
    private sealed class Ledger
    {
        private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
        private int _released;

        /// <summary>
        /// 是否已经持有该键
        /// </summary>
        /// <param name="key">锁键</param>
        /// <returns>已持有返回 true</returns>
        internal bool Contains(string key)
        {
            lock (_entries)
            {
                return _entries.ContainsKey(key);
            }
        }

        /// <summary>
        /// 进入一层
        /// </summary>
        /// <param name="key">锁键</param>
        /// <param name="handle">真实锁句柄; 重入时传 null</param>
        internal void Enter(string key, IDistributedLockHandle? handle)
        {
            lock (_entries)
            {
                if (_entries.TryGetValue(key, out Entry? entry))
                {
                    entry.Count++;

                    return;
                }

                _entries[key] = new Entry { Handle = handle };
            }
        }

        /// <summary>
        /// 退出一层
        /// </summary>
        /// <param name="key">锁键</param>
        /// <returns>该键剩余的层数</returns>
        internal int Exit(string key)
        {
            lock (_entries)
            {
                if (!_entries.TryGetValue(key, out Entry? entry))
                {
                    return 0;
                }

                return --entry.Count;
            }
        }

        /// <summary>
        /// 释放全部真实锁(事务结束或最外层返回时调用, 只生效一次)
        /// </summary>
        /// <returns>任务</returns>
        internal async Task ReleaseAsync()
        {
            if (Interlocked.Exchange(ref _released, 1) != 0)
            {
                return;
            }

            List<IDistributedLockHandle> handles;

            lock (_entries)
            {
                handles = _entries.Values
                    .Where(x => x.Handle is not null)
                    .Select(x => x.Handle!)
                    .ToList();

                _entries.Clear();
            }

            foreach (IDistributedLockHandle handle in handles)
            {
                await handle.DisposeAsync().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// 单个键的持有状态
        /// </summary>
        private sealed class Entry
        {
            /// <summary>
            /// 重入层数
            /// </summary>
            internal int Count { get; set; } = 1;

            /// <summary>
            /// 真实锁句柄(最外层那次抢到的)
            /// </summary>
            internal IDistributedLockHandle? Handle { get; set; }
        }
    }
}
