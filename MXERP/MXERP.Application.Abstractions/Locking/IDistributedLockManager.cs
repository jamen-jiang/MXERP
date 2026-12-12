namespace MXERP.Application.Abstractions.Locking;

/// <summary>
/// 分布式锁管理器
/// </summary>
public interface IDistributedLockManager
{
    /// <summary>
    /// 持有指定键的锁执行委托
    /// </summary>
    Task ExecuteAsync(
        string key,
        Func<Task> action,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);
}
