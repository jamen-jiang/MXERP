using System.Threading;
using System.Threading.Tasks;

namespace MXERP.Application.Common.Jobs;

/// <summary>
/// 后台任务调度端口(对应 Java 的 BackgroundJob)
/// </summary>
/// <remarks>
/// application 层只依赖此接口, 具体调度框架由 infrastructure 实现。
/// </remarks>
public interface IBackgroundJob
{
    /// <summary>
    /// 注册周期性任务(存在则更新)
    /// </summary>
    /// <param name="id">任务Id(调度框架内的唯一标识)</param>
    /// <param name="cron">cron 表达式</param>
    /// <param name="beanName">目标 Bean 名称</param>
    /// <param name="methodName">目标方法名</param>
    void ScheduleRecurring(string id, string cron, string beanName, string methodName);

    /// <summary>
    /// 删除周期性任务
    /// </summary>
    /// <param name="id">任务Id</param>
    void DeleteRecurring(string id);

    /// <summary>
    /// 立即执行一次任务逻辑(不影响周期性调度)
    /// </summary>
    /// <param name="beanName">目标 Bean 名称</param>
    /// <param name="methodName">目标方法名</param>
    void TriggerOnce(string beanName, string methodName);
}
