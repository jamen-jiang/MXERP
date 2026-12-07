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
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MXERP.Application;
using MXERP.Application.Workflows;
using MXERP.Infrastructure;
using MXERP.Infrastructure.Jobs;
using MXERP.Web;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using Snow.AspNetCore;
using Snow.AspNetCore.Authentication;
using Snow.AspNetCore.Middleware;
using Snow.AspNetCore.Serilog;
using Snow.Authorization;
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
using Snow.ObjectMapping;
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
    typeof(WebModule),
    typeof(InfrastructureModule),
    typeof(ApplicationModule),
    typeof(SnowCastleModule),
    typeof(SnowAspNetCoreModule),
    typeof(SnowAspNetCoreSerilogModule),
    typeof(SnowAuthenticationModule),
    typeof(SnowAuthorizationModule),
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
    typeof(SnowObjectMappingModule),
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
        // 框架模块不读配置节(与 ABP 一致): 选项由宿主给出。
        // 这些模块在 ConfigureServices 里就要用选项, 所以必须在这里绑 —— PreConfigureServices 全部跑完才开始执行任何模块的 ConfigureServices。
        Configure<SnowAuthenticationOptions>(context.Configuration.GetSection("Authentication"));
        Configure<RedisCacheOptions>(context.Configuration.GetSection("Redis"));

        Configure<EmailOptions>(context.Configuration.GetSection("Email"));
        Configure<FtpOptions>(context.Configuration.GetSection("Ftp"));
        // ==== Elsa: 全部配置由宿主通过 PreConfigure<IModule> 给, 框架模块只保留最小内置特性 ====
        // 持久化走 Dapper 而不是 EF Core: Elsa 3.10.2 的 EF 存储调 EF Core 10 的 API, 与基座的 EF Core 11 不兼容(GetQueryFilter 已删)。
        string elsaConnectionString = context.Configuration.GetConnectionString("Elsa")
            ?? throw new InvalidOperationException(
                "缺少配置 ConnectionStrings:Elsa: Elsa 需要持久化存储的位置(文件路径或连接串)。"
            );
        string hangfireConnectionString = context.Configuration.GetConnectionString("Hangfire")
            ?? throw new InvalidOperationException(
                "缺少配置 ConnectionStrings:Hangfire: Hangfire 需要持久化存储的位置(文件路径或连接串)。"
            );

        // Elsa 与 Hangfire 各自一个 SQLite 库, 两个消费方对参数的解析方式不同:
        //   ① Elsa(Dapper + FluentMigrator) 走 Microsoft.Data.Sqlite, 认 "Data Source=..." 连接串;
        //   ② Hangfire.Storage.SQLite 走 sqlite-net-pcl, 把参数当裸文件名, 直接给连接串会 CannotOpen。
        // 两者都把相对路径按"进程工作目录"解析(不是内容根), 从 IIS / 计划任务 / 别的目录启动时库文件会跑到别处,
        // 所以这里分别取出 DataSource 并按内容根补成绝对路径, 再各自拼回需要的形态。
        var elsaDatabase = new SqliteConnectionStringBuilder(elsaConnectionString);
        var hangfireDatabase = new SqliteConnectionStringBuilder(hangfireConnectionString);

        if (!Path.IsPathRooted(elsaDatabase.DataSource))
        {
            elsaDatabase.DataSource = Path.Combine(
                context.Services.GetHostingEnvironment().ContentRootPath,
                elsaDatabase.DataSource
            );
        }

        if (!Path.IsPathRooted(hangfireDatabase.DataSource))
        {
            hangfireDatabase.DataSource = Path.Combine(
                context.Services.GetHostingEnvironment().ContentRootPath,
                hangfireDatabase.DataSource
            );
        }

        // sqlite 不会自动建目录: 目录不存在时连接直接 CannotOpen。
        _ = Directory.CreateDirectory(Path.GetDirectoryName(elsaDatabase.DataSource)!);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(hangfireDatabase.DataSource)!);

        // Elsa 引擎: 由宿主直接注册(Snow.Workflows 已不再引用), 先挂最小内置特性, 再按需替换存储。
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

            // ② Dapper 存储: 连接提供者 + 启动即迁移(表结构与包版本对不上时先建/补)。
            elsa.UseDapper(dapper =>
            {
                dapper.DbConnectionProvider = _ => new SqliteDbConnectionProvider(
                    elsaDatabase.ToString()
                );
                dapper.UseMigrations(migrations =>
                    migrations.ConfigureRunner = runner =>
                        runner
                            .AddSQLite()
                            .WithGlobalConnectionString(elsaDatabase.ToString())
                            .WithMigrationsIn(
                                typeof(Elsa.Persistence.Dapper.Migrations.Identity.Initial).Assembly
                            )
                );
            });

            // ③ 只留引擎本体: Elsa 自带的 HTTP 端点(/workflows)、管理 API(/elsa/api) 与身份体系都不接。
            //    审批由业务侧 ApprovalWorkflowService 驱动, 不需要外部触发流程, 也不需要第二套登录入口。
        });

        // Hangfire 的配置全由宿主给: 框架不绑定任何存储库(与 ABP 一样), 用 PreConfigure 登记兼容级别、序列化器与存储。
        // 换库换包与 UseXxxStorage 即可: Hangfire.SqlServer / Hangfire.PostgreSql / Hangfire.MySql。
        context.Services.PreConfigure<IGlobalConfiguration>(configuration =>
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
        context.Services.PreConfigure<BackgroundJobServerOptions>(options =>
        {
            options.HeartbeatInterval = TimeSpan.FromMilliseconds(10000);
            options.WorkerCount = 100;
        });

        // Serilog 的输出目标、级别、Enrich 等全部由宿主给, SnowAspNetCoreSerilogModule 统一执行。
        context.Services.PreConfigure<LoggerConfiguration>(loggerConfiguration =>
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

        // 数据库结构迁移: FluentMigrator 只扫本程序集(MXERP/Migrations), 连接串取 SQL Server 业务库。
        // 这里不往应用容器里注册: ① Elsa 也给自己的 SQLite 迁移注册了一套 FluentMigrator, 共用一个容器
        // 会报 'More than one processor registered'; ② IMigrationRunner 是 scoped, 从根容器解析会被作用域
        // 校验拒绝。因此在 OnApplicationInitialization 里单独建容器执行迁移。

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
        // 数据库结构先对齐再铺管道: 已执行过的迁移会跳过, 所以每次启动都是幂等的;
        // 迁移失败直接抛出, 让应用启动失败, 避免表结构没对齐还带着跑。
        string migrationConnectionString = context.ServiceProvider
            .GetRequiredService<IConfiguration>()
            .GetConnectionString("Default")
            ?? throw new InvalidOperationException("缺少配置 ConnectionStrings:Default。");
        using (ServiceProvider migrationProvider = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddSqlServer()
                .WithGlobalConnectionString(migrationConnectionString)
                .ScanIn(typeof(MXERPModule).Assembly).For.All())
            .BuildServiceProvider())
        using (IServiceScope migrationScope = migrationProvider.CreateScope())
        {
            migrationScope.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
        }

        // 流程定义导入: 代码方式定义的流程要先写进 Elsa 的存储才能按标识启动(已导入的版本会跳过)。
        using (IServiceScope workflowScope = context.ServiceProvider.CreateScope())
        {
            // Elsa 的 SQLite 表结构平时由 RunMigrationsStartupTask 在首个 HTTP 请求时创建;
            // 这里只留引擎本体、没有 Elsa 的中间件, 所以自己在导入定义前跑一次迁移。
            workflowScope.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();

            workflowScope.ServiceProvider
                .GetRequiredService<IWorkflowDefinitionStorePopulator>()
                .PopulateStoreAsync(true)
                .GetAwaiter()
                .GetResult();
        }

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

        // 3) 后台作业仪表盘(/hangfire): 必须在认证/授权之前, 否则全局 FallbackPolicy 会先拦截匿名请求。
        app.UseSnowHangfireDashboard();

        // 4) 认证
        app.UseAuthentication();

        // 5) 授权
        app.UseAuthorization();

        // 6) 端点映射: 控制器 + OpenAPI / Scalar 文档
        app.MapControllers();
        app.UseSnowOpenApi(
            context.ServiceProvider.GetRequiredService<IConfiguration>()["OpenApi:Title"]
                ?? "MXERP API");
    }
}
