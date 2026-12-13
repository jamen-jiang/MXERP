using Microsoft.Extensions.Configuration;
using MXERP.Domain;
using MXERP.Infrastructure.Config;
using MXERP.Infrastructure.EFCore;
using Snow.Excel;
using Snow.Modules;
using Snow.ObjectMapping;

namespace MXERP.Infrastructure;

/// <summary>
/// 基础设施层模块: 查询服务、Excel、序列号、安全等"应用层端口"的实现。
/// <para>持久化实现(EF Core 上下文、实体配置、仓储)已拆到 <c>MXERP.Infrastructure.EFCore</c>,
/// 由 <see cref="EFCoreModule"/> 负责登记; 本模块声明依赖, 保证模块加载顺序在它之后。</para>
/// </summary>
[DependsOn(typeof(DomainModule))]
[DependsOn(typeof(EFCoreModule))]
[DependsOn(typeof(SnowObjectMappingModule))]
[DependsOn(typeof(SnowExcelModule))]
public sealed class InfrastructureModule : SnowModule
{
    /// <inheritdoc />
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        // 日志清理配置(对应 Java 侧 mxerp.log-cleanup): 保留月数与要清理的日志表。
        Configure<LogCleanupOptions>(context.Configuration.GetSection("LogCleanup"));
    }
}
