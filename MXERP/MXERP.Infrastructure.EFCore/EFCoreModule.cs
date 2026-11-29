using Microsoft.EntityFrameworkCore;
using MXERP.Domain;
using Snow.EntityFrameworkCore;
using Snow.Modularity;

namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// EF Core 模块: 承载 <c>MXERPDbContext</c> 与全部实体配置、仓储实现, 并选定默认数据库提供程序。
/// <para>拆成独立项目是为了把"持久化实现"与"查询服务/外部集成"分开: 前者随数据库一起演进,
/// 后者只依赖仓储接口。<c>SnowEntityFrameworkCoreModule</c> 会扫描本程序集, 自动登记
/// <c>MXERPDbContext</c> 与它每个 <c>DbSet</c> 对应的 <c>IRepository&lt;T&gt;</c>。</para>
/// <para>提供程序选择放在这里(而不是宿主): 想换库只改本模块一行 <c>UseSqlServer</c> → <c>UseSqlite</c> 等,
/// 领域、应用与基础设施的其余部分完全无感。</para>
/// </summary>
[DependsOn(typeof(DomainModule))]
[DependsOn(typeof(SnowEntityFrameworkCoreModule))]
[DependsOn(typeof(SnowEntityFrameworkCoreSqlServerModule))]
public sealed class EFCoreModule : SnowModule
{
    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // UseSqlServer 的第二个参数就是 Action<SqlServerDbContextOptionsBuilder>, 所有"连接级"细项都塞这里,
        // 不需要绕到 DbContext 自己的 OnConfiguring 里再配一遍。
        Configure<SnowDbContextOptions>(options =>
            options.UseSqlServer(sqlServer =>
            {
                // 单条 SQL 的超时(秒)。默认 30s 对报表/批量导入不够; 取消注释可完全关闭超时。
                //sqlServer.CommandTimeout(int.MaxValue);
                sqlServer.CommandTimeout(60 * 5);

                // 一次查询带多个集合导航时, 拆成多条 SQL 而不是一条笛卡尔积大 SQL(避免数据量放大)。
                sqlServer.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            })
        );
    }
}
