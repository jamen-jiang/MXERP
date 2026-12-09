using System.Globalization;
using System.Security.Claims;
using Hangfire.Client;
using Hangfire.Server;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Security.Claims;
using Snow.Users;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 任务上下文过滤器: 任务入队时记下当前登录用户, 任务执行时把身份恢复成该用户(对应 Java 侧 JobContextFilter)
/// </summary>
/// <remarks>
/// <para>Java 侧把 userId/userName 写进 JobRunr 的 job metadata, onProcessing 时塞回 SecurityContext,
/// 执行结束再清空(执行线程是复用的, 不清会污染下一个任务)。这里对应 Hangfire:</para>
/// <list type="number">
/// <item>入队(OnCreating)把当前用户的 Id 与名称写进作业参数, 参数随作业一起序列化, 重启后依然在;</item>
/// <item>执行前(OnPerforming)按 Id 查出用户, 用 <see cref="ICurrentPrincipalAccessor"/> 换掉当前主体 ——
/// 必须与作业调用处在同一执行流里: 主体访问器基于 AsyncLocal, 这样作用域里解析出来的 ICurrentUser 才看得到;</item>
/// <item>执行后(OnPerformed)释放替换句柄, 恢复原主体。</item>
/// </list>
/// <para>Java 侧重试耗尽还会推 websocket 通知, 本项目 SignalR 推送尚未迁移, 这里先只记错误日志。</para>
/// </remarks>
[SingletonService]
public sealed class JobContextFilter : IClientFilter, IServerFilter
{
    /// <summary>
    /// 作业参数名: 用户 Id
    /// </summary>
    private const string UserIdParameter = "mxerp.userId";

    /// <summary>
    /// 作业参数名: 用户名称(用户已被删时兜底展示用)
    /// </summary>
    private const string UserNameParameter = "mxerp.userName";

    /// <summary>
    /// 作业上下文项名: 主体替换句柄
    /// </summary>
    private const string PrincipalItemKey = "mxerp.principal";

    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<JobContextFilter> _logger;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="scopeFactory">作用域工厂</param>
    /// <param name="logger">日志</param>
    public JobContextFilter(IServiceScopeFactory scopeFactory, ILogger<JobContextFilter> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <inheritdoc />
    public void OnCreating(CreatingContext filterContext)
    {
        ArgumentNullException.ThrowIfNull(filterContext);

        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            ICurrentUser currentUser = scope.ServiceProvider.GetRequiredService<ICurrentUser>();
            if (currentUser.Id is not long userId)
            {
                // 周期任务到点入队时没有登录身份, 不写参数, 执行时也就不恢复身份。
                return;
            }

            filterContext.SetJobParameter(UserIdParameter, userId);
            filterContext.SetJobParameter(UserNameParameter, currentUser.Name ?? currentUser.UserName ?? string.Empty);
        }
        catch (Exception exception)
        {
            // 记上下文失败不能挡住入队, 与 Java 侧一样只记日志。
            _logger.LogWarning(exception, "保存任务上下文失败");
        }
    }

    /// <inheritdoc />
    public void OnCreated(CreatedContext filterContext)
    {
        // 入队后的回调: 上下文已在 OnCreating 里写进作业参数, 这里不需要处理。
        ArgumentNullException.ThrowIfNull(filterContext);
    }

    /// <inheritdoc />
    public void OnPerforming(PerformingContext filterContext)
    {
        ArgumentNullException.ThrowIfNull(filterContext);

        try
        {
            if (filterContext.GetJobParameter<long?>(UserIdParameter) is not long userId)
            {
                return;
            }

            User? user;
            ICurrentPrincipalAccessor principalAccessor;
            using (IServiceScope scope = _scopeFactory.CreateScope())
            {
                user = scope.ServiceProvider.GetRequiredService<IUserRepository>().FindAsync(userId).GetAwaiter().GetResult();
                principalAccessor = scope.ServiceProvider.GetRequiredService<ICurrentPrincipalAccessor>();
            }

            if (user is null)
            {
                _logger.LogWarning("恢复任务用户失败: userId={UserId} 不存在", userId);
                return;
            }

            List<Claim> claims =
            [
                new Claim(SnowClaimTypes.UserId, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(SnowClaimTypes.UserName, user.UserName),
                new Claim(SnowClaimTypes.Name, user.Name),
            ];

            // 替换句柄存到作业上下文里, OnPerformed 时释放; 不能放过滤器实例字段 —— 全局过滤器是单例, 会串任务。
            filterContext.Items[PrincipalItemKey] = principalAccessor.Change(claims);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "恢复任务用户失败");
        }
    }

    /// <inheritdoc />
    public void OnPerformed(PerformedContext filterContext)
    {
        ArgumentNullException.ThrowIfNull(filterContext);

        try
        {
            if (filterContext.Items.TryGetValue(PrincipalItemKey, out object? value))
            {
                filterContext.Items.Remove(PrincipalItemKey);
                (value as IDisposable)?.Dispose();
            }
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "清理任务上下文失败");
        }

        if (filterContext.Exception is not null)
        {
            // Java 侧这里会推 websocket 通知(等 SignalR 推送迁移后再补), 现在只落日志。
            _logger.LogError(filterContext.Exception, "任务执行失败: jobId={JobId}", filterContext.BackgroundJob.Id);
        }
    }
}
