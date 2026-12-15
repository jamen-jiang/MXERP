// MXERP 启动入口: 与 Snow.Sample.Web 同形 —— 建宿主 → 装配启动模块 → 驱动生命周期 → 跑。
// 服务注册(Hangfire 存储、Elsa 选项)全在 MXERPModule 的生命周期里做, Program 只负责装配与跑。
using MXERP;

// 显式初始化 Microsoft.Data.Sqlite 使用的 SQLitePCLRaw 提供程序。
// Elsa 迁移是应用启动后的第一个 SQLite 操作，不能依赖 Hangfire 等组件稍后替它初始化。
SQLitePCL.Batteries_V2.Init();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// 装配启动模块及其全部依赖, 并立即执行服务注册阶段
builder.AddApplication<MXERPModule>();

WebApplication app = builder.Build();

// 驱动模块生命周期(必须 Build 之后、Run 之前调用一次)
app.InitializeApplication();

await app.RunAsync();
