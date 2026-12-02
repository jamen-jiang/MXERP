using Elsa.Extensions;
using Elsa.Features.Services;
using Elsa.Persistence.Dapper.Extensions;
using Elsa.Persistence.Dapper.Services;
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
using MXERP.Infrastructure;
using MXERP.Infrastructure.Jobs;
using MXERP.Web;
using MXERP.Web.ExceptionHandling;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using Snow.AspNetCore;
using Snow.AspNetCore.Authentication;
using Snow.AspNetCore.Mvc;
using Snow.AspNetCore.RateLimiting;
using Snow.AspNetCore.Serilog;
using Snow.AspNetCore.SignalR;
using Snow.Authorization;
using Snow.Caching.StackExchangeRedis;
using Snow.Castle;
using Snow.Data;
using Snow.DistributedLocking;
using Snow.Emailing;
using Snow.EntityFrameworkCore;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Ftping;
using Snow.Hangfire;
using Snow.Http.Client;
using Snow.Json;
using Snow.Localization;
using Snow.Messaging;
using Snow.Modularity;
using Snow.ObjectMapping;
using Snow.OpenApi;
using Snow.Security;
using Snow.Timing;
using Snow.Tracing;
using Snow.Uow;
using Snow.Validation.FluentValidation;
using Snow.Workflows;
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
    typeof(SnowCastleCoreModule),
    typeof(SnowAspNetCoreModule),
    typeof(SnowAspNetCoreMvcModule),
    typeof(SnowRateLimitingModule),
    typeof(SnowAspNetCoreSerilogModule),
    typeof(SnowSignalRModule),
    typeof(SnowAuthenticationModule),
    typeof(SnowAuthorizationModule),
    typeof(SnowHangfireModule),
    typeof(SnowCachingStackExchangeRedisModule),
    typeof(SnowDataModule),
    typeof(SnowDistributedLockingModule),
    typeof(SnowEmailingModule),
    typeof(SnowEntityFrameworkCoreModule),
    typeof(SnowEntityFrameworkCoreSqlServerModule),
    typeof(SnowEventBusModule),
    typeof(SnowFtpingModule),
    typeof(SnowHttpClientModule),
    typeof(SnowJsonModule),
    typeof(SnowLocalizationModule),
    typeof(SnowMessagingModule),
    typeof(SnowObjectMappingModule),
    typeof(SnowOpenApiModule),
    typeof(SnowSecurityModule),
    typeof(SnowTimingModule),
    typeof(SnowTracingModule),
    typeof(SnowUowModule),
    typeof(SnowValidationFluentValidationModule),
    typeof(SnowWorkflowsModule)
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
        Configure<SnowOpenApiOptions>(context.Configuration.GetSection("OpenApi"));
        // 外部系统 HTTP 客户端(HKO / JPDB / MDDB / OMS): 客户端按契约接口名取 HttpClient:Clients:<名字> 整份覆盖。
        Configure<SnowHttpClientOptions>(context.Configuration.GetSection("HttpClient"));
        // ==== Elsa: 全部配置由宿主通过 PreConfigure<IModule> 给, 框架模块只保留最小内置特性 ====
        // 持久化走 Dapper 而不是 EF Core: Elsa 3.10.2 的 EF 存储调 EF Core 10 的 API, 与基座的 EF Core 11 不兼容(GetQueryFilter 已删)。
        string sqliteConnectionString = context.Configuration.GetConnectionString("SQLite")
            ?? throw new InvalidOperationException(
                "缺少配置 ConnectionStrings:SQLite: Elsa 需要持久化存储的位置(文件路径或连接串)。"
            );

        // Elsa 与 Hangfire 共用一个 SQLite 库, 但两个消费方对参数的解析方式不同:
        //   ① Elsa(Dapper + FluentMigrator) 走 Microsoft.Data.Sqlite, 认 "Data Source=..." 连接串;
        //   ② Hangfire.Storage.SQLite 走 sqlite-net-pcl, 把参数当裸文件名, 直接给连接串会 CannotOpen。
        // 两者都把相对路径按"进程工作目录"解析(不是内容根), 从 IIS / 计划任务 / 别的目录启动时库文件会跑到别处,
        // 所以这里统一取出 DataSource 并按内容根补成绝对路径, 再各自拼回需要的形态。
        var sqliteDatabase = new SqliteConnectionStringBuilder(sqliteConnectionString);

        if (!Path.IsPathRooted(sqliteDatabase.DataSource))
        {
            sqliteDatabase.DataSource = Path.Combine(
                context.Services.GetHostingEnvironment().ContentRootPath,
                sqliteDatabase.DataSource
            );
        }

        // sqlite 不会自动建目录: 目录不存在时连接直接 CannotOpen。
        _ = Directory.CreateDirectory(Path.GetDirectoryName(sqliteDatabase.DataSource)!);

        context.Services.PreConfigure<IModule>(elsa =>
        {
            // ① 持久化: 管理与运行时都换成 Dapper 存储(框架默认挂的是 EF Core)。
            elsa.UseWorkflowManagement(management => management.UseDapper(_ => { }));
            elsa.UseWorkflowRuntime(runtime => runtime.UseDapper(_ => { }));

            // ② Dapper 存储: 连接提供者 + 启动即迁移(表结构与包版本对不上时先建/补)。
            elsa.UseDapper(dapper =>
            {
                dapper.DbConnectionProvider = _ => new SqliteDbConnectionProvider(
                    sqliteDatabase.ToString()
                );
                dapper.UseMigrations(migrations =>
                    migrations.ConfigureRunner = runner =>
                        runner
                            .AddSQLite()
                            .WithGlobalConnectionString(sqliteDatabase.ToString())
                            .WithMigrationsIn(
                                typeof(Elsa.Persistence.Dapper.Migrations.Identity.Initial).Assembly
                            )
                );
            });

            // ③ 工作流 HTTP 端点(/workflows): 关掉时管理 API 仍在。
            elsa.UseHttp(http =>
            {
                http.UseCache(_ => { });
                http.ConfigureHttpOptions = httpOptions => httpOptions.BasePath = "/workflows";
            });

            // ④ 管理 API(/elsa/api): 工作流定义的增删改查与手动触发。
            elsa.UseWorkflowsApi();

            // ⑤ 代码方式定义的工作流: 有工作流类时用 context.Services.AddWorkflow<XxxWorkflow>() 登记; MXERP 目前还没有。

            // ⑥ 身份(Identity): 一样是 Dapper 存储, 管理员账号与令牌有效期由宿主给。
            elsa.UseIdentity(identity =>
            {
                identity.UseDapper(_ => { });

                // 管理员账号: 每个租户激活时按用户名/密码/角色建一次(幂等)。
                identity.UseDefaultAdmin("admin", "Admin@123456", "admin");

                // 令牌: 签名密钥不配就用 Elsa 的默认值, 这里用代码改有效期。
                identity.TokenOptions = token =>
                {
                    // 签发 JWT 必须有密钥: 不给就抛 "No signing key configured", 登录端点直接 500。
                    token.SigningKey = "mxerp-elsa-signing-key-please-change-0123456789";
                    token.AccessTokenLifetime = TimeSpan.FromHours(8);
                    token.RefreshTokenLifetime = TimeSpan.FromDays(7);
                };
            });
        });

        // Hangfire 的配置全由宿主给: 框架不绑定任何存储库(与 ABP 一样), 用 PreConfigure 登记兼容级别、序列化器与存储。
        // 换库换包与 UseXxxStorage 即可: Hangfire.SqlServer / Hangfire.PostgreSql / Hangfire.MySql。
        context.Services.PreConfigure<IGlobalConfiguration>(configuration =>
            configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSQLiteStorage(sqliteDatabase.DataSource)
                .UseFilter(
                    new AutomaticRetryAttribute
                    {
                        Attempts = 3,
                        ExceptOn =
                        [
                            typeof(BusinessException),
                            typeof(EntityNotFoundException),
                            typeof(UserFriendlyException),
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

        // 任务上下文过滤器: 入队时记下登录用户, 执行时恢复身份(对应 Java 侧 JobContextFilter)。
        // Hangfire 的全局过滤器是静态集合, 而过滤器要拿 DI 里的作用域工厂, 只能在 DI 就绪后挂。
        GlobalJobFilters.Filters.Add(context.ServiceProvider.GetRequiredService<JobContextFilter>());

        IApplicationBuilder app = context.GetApplicationBuilder();

        // 0) 异常信封适配: 异常分类与消息转换复用 Snow 的 IExceptionToErrorInfoConverter / IHttpExceptionStatusCodeFinder,
        //    这里只负责把错误信息适配成 ApiDto 信封; HTTP 除 401 外保持 200 + body.status。
        app.UseMiddleware<ApiDtoExceptionMiddleware>();

        // 0.1) 不挂 Snow 的异常处理中间件: 它输出 SnowRemoteServiceErrorResponse 的 {error:{...}} 原生信封,
        //       与前端 ApiDto 契约不一致; 上面的适配中间件复用 Snow 的转换器, 但保留 ApiDto 信封。

        // 1) 链路标识: 必须最外层 —— 认证失败 / 授权拒绝 / 路由没匹配(404) 的响应也要带回 X-Correlation-Id
        app.UseSnowCorrelationId();

        // 2) 请求级日志上下文增强: 尽量靠外, 让后续中间件与业务日志都带上 用户 / 租户 / 链路;
        //    要能读到链路标识, 所以排在 UseSnowCorrelationId 之内
        app.UseSnowSerilogEnrichers();

        // 3) 路由: 后续限流与端点映射都依赖它先把 endpoint 解析出来
        app.UseRouting();

        // 4) 限流: 必须在 UseRouting() 之后 —— 限流策略挂在端点元数据上, 路由之前读不到会静默失效
        app.UseSnowRateLimiting();

        // 5) 认证
        app.UseAuthentication();

        // 5.1) 授权结果翻译: 必须在认证之后、授权之前 —— 授权中间件是短路式的, 只有在外层才能改写它写下的 403。
        //      401 保留原样(前端 alova 的 tokenRefresher 靠真 401 触发刷新), 403 翻成 200 + body.status。
        app.UseMiddleware<AuthorizationResponseMiddleware>();

        // 6) 授权
        app.UseAuthorization();

        // 7) 后台作业仪表盘(/hangfire): 授权之后、端点之前 —— 终端分支, 早于授权就对匿名请求可见
        app.UseSnowHangfireDashboard();

        // 8) 工作流 HTTP 端点(/workflows): 同上, 终端分支, 落点必须在授权之后
        app.UseSnowWorkflows();

        // 9) 端点映射: 管道最后一步, 统一展开各模块登记的端点(含 OpenAPI / Scalar 文档)
        app.UseSnowEndpoints();
    }
}
