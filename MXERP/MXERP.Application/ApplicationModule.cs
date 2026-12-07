using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MXERP.Application.Common.Behaviors;
using MXERP.Application.Common.Integration.HkoTracking;
using MXERP.Application.Common.Integration.Jpdb;
using MXERP.Application.Common.Integration.Mddb;
using MXERP.Application.Common.Integration.Oms;
using MXERP.Application.Common.Locking;
using MXERP.Application.Config;
using MXERP.Domain;
using Snow.EventBus;
using Snow.Messaging;
using Snow.Modules;

namespace MXERP.Application;

/// <summary>
/// 应用层模块: 承载命令/查询与处理器(对应 Java 的 mxerp-application)
/// <para>处理器由 Snow.Messaging 的约定扫描注册, 不需要手写登记; 但扫描范围是显式程序集,
/// 不登记就一个处理器都扫不到 —— 所以本模块在自己的 <c>PreConfigureServices</c> 里把自己登记进去。</para>
/// <para>登记必须写在 <c>PreConfigureServices</c>: 消息模块在它的 <c>ConfigureServices</c> 里就取选项快照,
/// 而本模块依赖它(拓扑序在后面), 写进 <c>ConfigureServices</c> 就晚了。</para>
/// </summary>
[DependsOn(typeof(DomainModule))]
[DependsOn(typeof(SnowMessagingModule))]
[DependsOn(typeof(SnowEventBusModule))]
public sealed class ApplicationModule : SnowModule
{
    /// <inheritdoc />
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        // 分布式锁 AOP: 标了 [DistributedLock] 的处理器由 DistributedLockInterceptor 代理。
        // 与 SnowUowModule / SnowValidationModule 同构 —— 谁提供能力谁接线, 业务侧只标特性。
        context.Services.OnRegistered(registration =>
        {
            // Snow 0.1.0 的 OnRegistered 变成非泛型回调: 逐条注册检查, 标了 [DistributedLock] 的类型加拦截器。
            if (DistributedLockAttribute.ShouldIntercept(registration.ImplementationType))
            {
                registration.Interceptors.Add<DistributedLockInterceptor>();
            }
        });

        // 事件总线同样按显式程序集扫描订阅者: 不配就没有任何订阅者。
        Configure<SnowEventBusOptions>(options =>
            options.RegisterServicesFromAssemblyContaining<ApplicationModule>()
        );

        // 业务配置绑定 appsettings 的 MXERP 节(对应 Java 侧 @ConfigurationProperties(prefix = "mxerp") 的 MXERPConfig)。
        Configure<MXERPOptions>(context.Configuration.GetSection("MXERP"));

        // 邮件发送配置(对应 Java 侧 mxerp.email-send): 统计报表定时邮件的收件人/标题/正文。
        Configure<EmailSendOptions>(context.Configuration.GetSection("EmailSend"));

        // 日志清理配置(对应 Java 侧 mxerp.log-cleanup): 保留月数与要清理的日志表。
        Configure<LogCleanupOptions>(context.Configuration.GetSection("LogCleanup"));

        // 报表模板目录与数据源别名: 对应 Java 侧 AppConfig.PdfReportConfig。
        AppSetting.Configure(context.Configuration);

        // 外部系统 HTTP 客户端(对应 Java 侧 @ImportHttpServices + *HttpApi 接口)。
        // Snow 0.1.0 已删声明式代理: typed client + SnowHttpClient, 按 HttpClient:Clients:<名字> 配基地址与超时。
        RegisterHttpServiceClient<IHkoTrackingClient, HkoTrackingClient>(context, "HkoTracking");
        RegisterHttpServiceClient<IJpdbClient, JpdbClient>(context, "Jpdb");
        RegisterHttpServiceClient<IMddb65102Client, Mddb65102Client>(context, "Mddb65102");
        RegisterHttpServiceClient<IMddb65127Client, Mddb65127Client>(context, "Mddb65127");
        RegisterHttpServiceClient<IOmsClient, OmsClient>(context, "Oms");

        // 消息模块按显式程序集扫描处理器: 不配就没有 handler。
        // 命令/查询处理器全在本程序集; 宿主与 Web 层一个都没有, 且本层看不到它们(反向引用会循环), 所以只登记自己。
        Configure<SnowMessagingOptions>(options =>
        {
            options.RegisterServicesFromAssemblyContaining<ApplicationModule>();

            // 管道行为: 一行登记一个开放泛型行为, 对所有命令/查询生效(默认瞬态)。
            // 工作单元: 只包命令(不包查询), 开事务帧, 提交/回滚; 先登记在外层。
            options.AddOpenBehavior(typeof(UnitOfWorkBehavior<,>));
            // 命令日志: 记录命令名称/耗时/请求/响应/异常, 由后台任务异步落库(对应 Java 的 CommandLoggingInterceptor)。
            // 日志行为位于工作单元内层: 事务回滚不影响日志投递(日志走独立的后台任务)。
            options.AddOpenBehavior(typeof(CommandLoggingBehavior<,>));

            // 需要指定生命周期时: options.AddOpenBehavior(typeof(LoggingBehavior<,>), ServiceLifetime.Scoped);
            // 只对某一个封闭类型生效时: options.Behaviors.Add(new SnowMessagingBehavior(typeof(LoggingBehavior<GetUserQuery, string>), ServiceLifetime.Transient));
        });
    }

    /// <summary>
    /// 按 HttpClient:Clients:&lt;name&gt; 节登记一个 typed HTTP 客户端(基地址 + 超时)。
    /// </summary>
    private static void RegisterHttpServiceClient<TInterface, TImplementation>(ServiceConfigurationContext context, string name)
        where TInterface : class
        where TImplementation : class, TInterface
    {
        IConfigurationSection section = context.Configuration.GetSection($"HttpClient:Clients:{name}");
        string baseAddress = section["BaseAddress"] ?? throw new InvalidOperationException($"缺少配置 HttpClient:Clients:{name}.BaseAddress。");
        TimeSpan timeout = TimeSpan.TryParse(section["Timeout"], out TimeSpan parsed) ? parsed : TimeSpan.FromSeconds(30);

        context.Services.AddHttpClient<TInterface, TImplementation>(client =>
        {
            client.BaseAddress = new Uri(baseAddress);
            client.Timeout = timeout;
        });
    }
}
