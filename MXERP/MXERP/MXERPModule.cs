using System.Text.Json;
using Elsa.Extensions;
using Elsa.Features.Services;
using Elsa.Persistence.Dapper.Extensions;
using Elsa.Persistence.Dapper.Services;
using Elsa.Workflows.Runtime;
using FluentMigrator.Runner;
using Hangfire;
using Hangfire.Storage.SQLite;
using Medallion.Threading;
using Medallion.Threading.Redis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using MXERP.Application;
using MXERP.Application.Workflows;
using MXERP.Infrastructure;
using MXERP.Infrastructure.Core;
using MXERP.Infrastructure.Core.Jobs;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using Snow.AspNetCore;
using Snow.AspNetCore.Authentication;
using Snow.AspNetCore.Middleware;
using Snow.AspNetCore.Serilog;
using Snow.Caching.StackExchangeRedis;
using Snow.Castle;
using Snow.DistributedLocking;
using Snow.Emailing;
using Snow.EntityFrameworkCore;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Ftping;
using Snow.Http.Client;
using Snow.Hangfire;
using Snow.Json;
using Snow.Messaging;
using Snow.Modules;
using Snow.OpenApi;
using Snow.Security;
using Snow.Timing;
using Snow.Uow;
using StackExchange.Redis;

namespace MXERP;

/// <summary>
/// MXERP 宿主模块: 一次性 <c>DependsOn</c> 框架全部能力模块与各实现提供者(与 Snow.Sample.Web 的 SampleModule 同形)。
/// <para>按 Snow 约定, 管道由宿主模块在 <see cref="OnApplicationInitialization"/> 里手写。</para>
/// </summary>
[DependsOn(
    typeof(InfrastructureModule),
    typeof(InfrastructureCoreModule),
    typeof(ApplicationModule),
    typeof(SnowCastleModule),
    typeof(SnowAspNetCoreModule),
    typeof(SnowAspNetCoreSerilogModule),
    typeof(SnowAuthenticationModule),
    typeof(SnowHangfireModule),
    typeof(SnowCachingStackExchangeRedisModule),
    typeof(SnowDistributedLockingModule),
    typeof(SnowEmailingModule),
    typeof(SnowEntityFrameworkCoreModule),
    typeof(SnowEntityFrameworkCoreSqlServerModule),
    typeof(SnowEventBusModule),
    typeof(SnowFtpingModule),
    typeof(SnowHttpClientModule),
    typeof(SnowJsonModule),
    typeof(SnowMessagingModule),
    typeof(SnowOpenApiModule),
    typeof(SnowSecurityModule),
    typeof(SnowTimingModule),
    typeof(SnowUowModule)
)]
public sealed class MXERPModule : SnowModule
{
    /// <inheritdoc />
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        // 应用统一使用本地时间，Snow 的模型绑定与 JSON 转换器按此基准自动归一化日期时间。
        Configure<SnowClockOptions>(options =>
        {
            options.Kind = DateTimeKind.Local;
        });

        // 前端按 camelCase 属性名读取 data.status / data.message, 必须显式配置命名策略。
        // Snow 的 AddSnowJson 只配了转换器, 没有命名策略。
        // 注意: 这里只配 PropertyNamingPolicy, 不配 DictionaryKeyPolicy —— 字典键是业务属性 Code
        // (如 SPH/CYL/SAG/CThk), 前端按原值取列, 一旦套上 CamelCase 就会变成 sph/cyl 导致取值全部落空。
        Configure<JsonOptions>(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        // 日期时间统一输出 "yyyy-MM-dd HH:mm:ss", 不再吐 2025-04-10T15:02:27.66 这种 ISO 串。
        // Snow 的 SnowDateTimeConverter 会给每个 DateTime / DateTime? 属性挂 CustomConverter, 输出格式取 SnowJsonOptions.OutputDateTimeFormat。
        Configure<SnowJsonOptions>(options =>
        {
            options.OutputDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        });

        // 框架模块不读配置节(与 ABP 一致): 选项由宿主给出。
        // 这些模块在 ConfigureServices 里就要用选项, 所以必须在这里绑 —— PreConfigureServices 全部跑完才开始执行任何模块的 ConfigureServices。
        Configure<SnowAuthenticationOptions>(context.Configuration.GetSection("Authentication"));
        Configure<RedisCacheOptions>(context.Configuration.GetSection("Redis"));

        Configure<EmailOptions>(context.Configuration.GetSection("Email"));
        Configure<FtpOptions>(context.Configuration.GetSection("Ftp"));

        string hangfireConnectionString = context.Configuration.GetConnectionString("Hangfire")
            ?? throw new InvalidOperationException(
                "缺少配置 ConnectionStrings:Hangfire: Hangfire 需要持久化存储的位置(文件路径或连接串)。"
            );

        // Hangfire 使用独立 SQLite 库: sqlite-net-pcl 把参数当裸文件名, 直接给连接串会 CannotOpen。
        // 相对路径按"进程工作目录"解析(不是内容根), 从 IIS / 计划任务 / 别的目录启动时库文件会跑到别处,
        // 所以取出 DataSource 并按内容根补成绝对路径。
        var hangfireDatabase = new SqliteConnectionStringBuilder(hangfireConnectionString);
        if (!Path.IsPathRooted(hangfireDatabase.DataSource))
        {
            hangfireDatabase.DataSource = Path.Combine(
                context.Services.GetHostingEnvironment().ContentRootPath,
                hangfireDatabase.DataSource
            );
        }

        // sqlite 不会自动建目录: 目录不存在时连接直接 CannotOpen。
        _ = Directory.CreateDirectory(Path.GetDirectoryName(hangfireDatabase.DataSource)!);

        // Hangfire 的配置全由宿主给: 框架不绑定任何存储库(与 ABP 一样), 用 PreConfigure 登记兼容级别、序列化器与存储。
        // 换库换包与 UseXxxStorage 即可: Hangfire.SqlServer / Hangfire.PostgreSql / Hangfire.MySql。
        PreConfigure<IGlobalConfiguration>(configuration =>
            configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSQLiteStorage(hangfireDatabase.DataSource)
                .UseFilter(
                    new AutomaticRetryAttribute
                    {
                        Attempts = 3,
                        ExceptOn =
                        [
                            typeof(BusinessException),
                            typeof(EntityNotFoundException),
                        ],
                        //OnAttemptsExceeded = AttemptsExceededAction.Fail,
                    }
                )
        );

        // Hangfire 服务端参数: 队列、心跳、WorkerCount, 由 SnowHangfireModule 的 AddHangfireServer 统一执行。
        PreConfigure<BackgroundJobServerOptions>(options =>
        {
            options.HeartbeatInterval = TimeSpan.FromMilliseconds(10000);
            options.WorkerCount = 100;
        });

        // Serilog 的输出目标、级别、Enrich 等全部由宿主给, SnowAspNetCoreSerilogModule 统一执行。
        PreConfigure<LoggerConfiguration>(loggerConfiguration =>
        {
            // MSSQL 表名与列结构由宿主决定; 示例沿用 SystemLog 表, 表需预先存在。
            var columnOptions = new ColumnOptions();
            var sinkOptions = new MSSqlServerSinkOptions
            {
                TableName = "SystemLog",
                AutoCreateSqlTable = false,
            };

            loggerConfiguration
                .MinimumLevel.Error()
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: context.Configuration.GetConnectionString("Default")
                        ?? throw new InvalidOperationException(
                            "缺少配置 ConnectionStrings:Default。"
                        ),
                    sinkOptions: sinkOptions,
                    columnOptions: columnOptions
                );
        });
    }

    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        string[] corsOrigins = context.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
            });
        });

        // Elsa 引擎: 由宿主直接注册(Snow.Workflows 已不再引用), 先挂最小内置特性, 再按需替换存储。
        // 持久化走 Dapper 而不是 EF Core: Elsa 的 EF 存储与基座 EF Core 11 不兼容。
        string elsaConnectionString = context.Configuration.GetConnectionString("Elsa")
            ?? throw new InvalidOperationException(
                "缺少配置 ConnectionStrings:Elsa: Elsa 需要持久化存储的位置(文件路径或连接串)。"
            );
        var elsaDatabase = new SqliteConnectionStringBuilder(elsaConnectionString);
        if (!Path.IsPathRooted(elsaDatabase.DataSource))
        {
            elsaDatabase.DataSource = Path.Combine(
                context.Services.GetHostingEnvironment().ContentRootPath,
                elsaDatabase.DataSource
            );
        }
        _ = Directory.CreateDirectory(Path.GetDirectoryName(elsaDatabase.DataSource)!);

        context.Services.AddElsa(elsa =>
        {
            // 引擎最小内置特性: 表达式、JS 表达式、内存缓存(对齐原先 Snow.Workflows 模块的加载方式)
            elsa.UseExpressions(_ => { });
            elsa.UseJavaScript((global::Elsa.Expressions.JavaScript.Features.JavaScriptFeature _) => { });
            elsa.UseMemoryCache(_ => { });

            // ① 持久化: 管理与运行时都换成 Dapper 存储(框架默认挂的是 EF Core)。
            elsa.UseWorkflowManagement(management =>
            {
                management.UseCache(_ => { });
                management.UseDapper(_ => { });
            });
            elsa.UseWorkflowRuntime(runtime =>
            {
                runtime.UseCache(_ => { });
                runtime.UseDefaultRuntime(_ => { });
                runtime.UseDapper(_ => { });

                // 代码方式定义的流程: 运行时按类名导入定义(Elsa 的默认定义标识就是类名), 见 MXERP.Application/Workflows。
                runtime.AddWorkflow<PurchaseRequisitionApproval>();
            });

            // ② Dapper 存储: 配置 SQLite 连接；表结构由上面的 Elsa 自带迁移维护。
            elsa.UseDapper(dapper =>
            {
                dapper.DbConnectionProvider = _ => new SqliteDbConnectionProvider(
                    elsaDatabase.ToString()
                );

                // 使用 Elsa 自带的迁移配置；只迁移 Elsa SQLite 库，不涉及业务 SQL Server。
                dapper.UseMigrations(migrations =>
                    migrations.ConfigureRunner = runner => runner
                        .AddSQLite()
                        .WithGlobalConnectionString(elsaDatabase.ToString())
                        .WithMigrationsIn(
                            typeof(Elsa.Persistence.Dapper.Migrations.Management.Initial).Assembly
                        ));
            });

            // ③ 只留引擎本体: Elsa 自带的 HTTP 端点(/workflows)、管理 API(/elsa/api) 与身份体系都不接。
            //    审批由业务侧 ApprovalWorkflowService 驱动, 不需要外部触发流程, 也不需要第二套登录入口。
        });

        // JsonPayloadSerializer 从根容器解析非泛型 ILogger，FluentMigrator 却把它注册为 Scoped。
        // 只替换这一条注册的生命周期，继续使用现有日志工厂，不影响 ILogger<T>。
        context.Services.Replace(ServiceDescriptor.Singleton<ILogger>(provider =>
            provider.GetRequiredService<ILoggerFactory>().CreateLogger("Elsa")));

        // 业务库结构变更见 Migrations/Sql(01..09), 由人工按编号执行, 应用启动不再自动迁移。

        // OpenAPI 文档: Snow 0.1.0 由宿主的 AddSnowOpenApi 注册, 标题/版本取 OpenApi 节。
        context.Services.AddSnowOpenApi(
            context.Configuration["OpenApi:Title"] ?? "MXERP API",
            context.Configuration["OpenApi:Version"] ?? "v1");

        // 分布式锁: 与 ABP 一样, 框架包不带任何远程后端 —— 宿主自己引用 DistributedLock.Redis 并注册锁提供者。
        context.Services.TryAddSingleton<IDistributedLockProvider>(
            provider => new RedisDistributedSynchronizationProvider(
                provider.GetRequiredService<IConnectionMultiplexer>().GetDatabase()
            )
        );
    }

    /// <inheritdoc />
    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        // Snow 约定: 模块不铺管道, 整条管道由宿主模块在这里按行序手写(对齐 ABP 模板)。
        // 下面把框架各能力包提供的 UseSnowXxx 逐一接上, 书写顺序即中间件的嵌套顺序(先挂的在最外层)。
        // 业务库表结构不再由应用自动迁移: 按 Migrations/Sql/01..09 的顺序人工执行。

        // Elsa 的 RunMigrationsStartupTask 先迁移 SQLite 表结构，
        // 随后 PopulateRegistriesStartupTask 自动导入代码方式定义的流程，无需在管道装配前手动重复执行。

        // 任务上下文过滤器: 入队时记下登录用户, 执行时恢复身份(对应 Java 侧 JobContextFilter)。
        // Hangfire 的全局过滤器是静态集合, 而过滤器要拿 DI 里的作用域工厂, 只能在 DI 就绪后挂。
        GlobalJobFilters.Filters.Add(context.ServiceProvider.GetRequiredService<JobContextFilter>());

        WebApplication app = context.GetWebApplication();

        // 0) 全局异常: Snow 原生中间件, 输出 ApiResult。
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // 1) 请求级日志上下文增强: 链路标识取 TraceIdentifier(Snow.AspNetCore.Serilog), 尽量靠外。
        app.UseSnowSerilogEnrichers();

        // 2) 路由
        app.UseRouting();

        // 3) CORS: 必须紧跟路由并位于认证之前，让跨域 OPTIONS 预检直接响应，不能进入 JWT 鉴权。
        app.UseCors();

        // 4) 后台作业仪表盘(/hangfire): 必须在认证/授权之前, 否则全局 FallbackPolicy 会先拦截匿名请求。
        app.UseSnowHangfireDashboard();

        // 5) 认证
        app.UseAuthentication();

        // 6) 授权
        app.UseAuthorization();

        // 7) 端点映射: 控制器 + OpenAPI / Scalar 文档
        app.MapControllers();
        app.UseSnowOpenApi(
            context.ServiceProvider.GetRequiredService<IConfiguration>()["OpenApi:Title"]
                ?? "MXERP API");
    }
}
