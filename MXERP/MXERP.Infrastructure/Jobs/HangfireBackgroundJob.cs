using MXERP.Application.Common.Jobs;
using Snow.DependencyInjection;
using Snow.Hangfire;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 后台任务调度实现: 对应 Java 侧 JobRunrBackgroundJobAdapter
/// </summary>
/// <remarks>
/// <para>Java 的 lambda 只捕获 beanName/methodName 两个字符串, 执行时再由 JobInvoker 反射调用,
/// 因为反射对象(Method、Bean)无法序列化。这里保持同样结构: 调度时把两个字符串作为参数交给
/// <see cref="JobInvoker"/>, Hangfire 序列化的只是参数, 不含类型信息。</para>
/// </remarks>
[Dependency(ServiceLifetime.Singleton)]
public sealed class HangfireBackgroundJob : IBackgroundJob
{
    private readonly IBackgroundJobScheduler _scheduler;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="scheduler">Snow 调度入口</param>
    public HangfireBackgroundJob(IBackgroundJobScheduler scheduler)
    {
        _scheduler = scheduler;
    }

    /// <inheritdoc />
    public void ScheduleRecurring(string id, string cron, string beanName, string methodName)
    {
        // 时区必须显式给: Snow 的调度默认 UTC, 而 Job 表里的 cron 是按服务器本地时间配的(沿用 Java 侧 Spring cron 语义)。
        _scheduler.ScheduleRecurring<JobInvoker>(id, cron, x => x.Invoke(beanName, methodName), TimeZoneInfo.Local);
    }

    /// <inheritdoc />
    public void DeleteRecurring(string id)
    {
        _scheduler.DeleteRecurring(id);
    }

    /// <inheritdoc />
    public void TriggerOnce(string beanName, string methodName)
    {
        _scheduler.TriggerOnce<JobInvoker>(x => x.Invoke(beanName, methodName));
    }
}
