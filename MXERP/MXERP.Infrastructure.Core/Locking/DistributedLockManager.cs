using MXERP.Application.Abstractions.Locking;
using Snow.DependencyInjection;
using Snow.DistributedLocking;
using Snow.Exceptions;
using Snow.Uow;

namespace MXERP.Infrastructure.Core.Locking;

/// <summary>
/// 分布式锁管理器(对应 Java 侧 <c>DistributedLockExecutor</c>)
/// <para>把业务包成委托传进来, 锁在委托返回后释放: 有活动工作单元时挂到
/// <see cref="IUnitOfWork.OnCompleted"/> 提交后释放, 未提交由 <see cref="IUnitOfWork.Disposed"/> 兜底释放;
/// 没有工作单元时委托返回即放 —— 与 Java 侧 <c>DistributedLockExecutorImpl.execute</c> 完全一致。</para>
/// <para>可重入: 同一条执行链上重复要同一个键不重复抢锁(对应 Redisson <c>RLock</c> 的重入计数),
/// 谁抢到谁负责释放。没有工作单元时沿执行流逐层记账 —— 每层只持有并释放自己抢到的那把锁,
/// 嵌套里换了键也不会碰到外层已经握着的锁。</para>
/// </summary>
[SingletonService]
public sealed class DistributedLockManager : IDistributedLockManager
{
    private readonly IDistributedLock _distributedLock;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    /// <summary>
    /// 没有工作单元时沿执行流传递的持有记录; 每层执行只指向自己那本账, 父层通过 <see cref="Ledger.Parent"/> 串起来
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
    /// <exception cref="BusinessException">抢锁失败</exception>
    public async Task ExecuteAsync(
        string key,
        Func<Task> action,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        IUnitOfWork? unitOfWork = _unitOfWorkManager.Current;

        // 1. 有工作单元: 记账挂在工作单元上, 跨命令与事件处理器共用, 等提交/回滚再放
        if (unitOfWork is not null)
        {
            // 账本挂在工作单元上, 提交后 OnCompleted 释放, 未提交 Disposed 兜底释放
            LockLedgerApi api = unitOfWork.GetOrAddApi(static () => new LockLedgerApi());
            Ledger ledger = api.Ledger;

            if (!ledger.Contains(key))
            {
                IDistributedLockHandle handle = await AcquireAsync(key, timeout, cancellationToken).ConfigureAwait(false);

                ledger.Enter(key, handle);

                // 事务提交之后才放锁, 与 Java 的 afterCompletion 一致
                unitOfWork.OnCompleted(ledger.ReleaseAsync);

                // Dispose 兜底: 工作单元被释放而没提交时(回滚/异常路径)放锁; 释放本身幂等
                unitOfWork.Disposed += (_, _) => _ = ledger.ReleaseQuietlyAsync();
            }

            await action().ConfigureAwait(false);

            return;
        }

        // 2. 没有工作单元: 先看执行链上是否已经有人握着这个键
        Ledger? parent = _current.Value;

        if (ContainsInChain(parent, key))
        {
            await action().ConfigureAwait(false);

            return;
        }

        // 3. 没握着: 抢锁并把自己那本账挂到执行流上, 委托返回后只放自己这把
        IDistributedLockHandle acquired = await AcquireAsync(key, timeout, cancellationToken).ConfigureAwait(false);

        var current = new Ledger(parent);

        current.Enter(key, acquired);
        _current.Value = current;

        try
        {
            await action().ConfigureAwait(false);
        }
        finally
        {
            _current.Value = parent;

            await current.ReleaseAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// 抢锁, 抢不到抛业务异常
    /// </summary>
    /// <param name="key">锁键</param>
    /// <param name="timeout">等锁上限</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>锁句柄</returns>
    /// <exception cref="BusinessException">抢锁失败</exception>
    private async Task<IDistributedLockHandle> AcquireAsync(string key, TimeSpan? timeout, CancellationToken cancellationToken)
    {
        IDistributedLockHandle handle = await _distributedLock
            .TryAcquireAsync(key, timeout ?? Timeout.InfiniteTimeSpan, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new UserFriendlyException("获取分布式锁失败: " + key);

        return handle;
    }

    /// <summary>
    /// 沿父链查找某个键是否已被外层持有
    /// </summary>
    /// <param name="ledger">最内层账本</param>
    /// <param name="key">锁键</param>
    /// <returns>已持有返回 true</returns>
    private static bool ContainsInChain(Ledger? ledger, string key)
    {
        for (Ledger? cursor = ledger; cursor is not null; cursor = cursor.Parent)
        {
            if (cursor.Contains(key))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 挂在工作单元上的锁账本容器: 提交后由 OnCompleted 释放; 未提交就释放由 Disposed 兜底(幂等)。
    /// </summary>
    private sealed class LockLedgerApi
    {
        /// <summary>
        /// 本工作单元上持有的锁
        /// </summary>
        internal Ledger Ledger { get; } = new Ledger(null);
    }

    /// <summary>
    /// 一层执行(或一个工作单元)上的持有记录
    /// </summary>
    private sealed class Ledger
    {
        private readonly Dictionary<string, IDistributedLockHandle> _entries = new(StringComparer.Ordinal);
        private int _released;

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="parent">外层账本; 最外层为 null</param>
        internal Ledger(Ledger? parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 外层账本
        /// </summary>
        internal Ledger? Parent { get; }

        /// <summary>
        /// 本层是否持有该键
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
        /// 记下本层抢到的锁
        /// </summary>
        /// <param name="key">锁键</param>
        /// <param name="handle">锁句柄</param>
        internal void Enter(string key, IDistributedLockHandle handle)
        {
            lock (_entries)
            {
                _entries[key] = handle;
            }
        }

        /// <summary>
        /// 释放本层抢到的全部锁, 只生效一次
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
                handles = [.. _entries.Values];

                _entries.Clear();
            }

            foreach (IDistributedLockHandle handle in handles)
            {
                await handle.DisposeAsync().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// 释放本层抢到的全部锁, 失败不外抛
        /// <para>供 <see cref="IUnitOfWork.Disposed"/> 兜底使用: 释放发生在 Dispose 期间, 没有可上报异常的位置。</para>
        /// </summary>
        /// <returns>任务</returns>
        internal async Task ReleaseQuietlyAsync()
        {
            try
            {
                await ReleaseAsync().ConfigureAwait(false);
            }
            catch
            {
                // 释放是尽力而为: 与 UnitOfWork.RollbackAllAsync 一致, 吞掉失败
            }
        }
    }
}
