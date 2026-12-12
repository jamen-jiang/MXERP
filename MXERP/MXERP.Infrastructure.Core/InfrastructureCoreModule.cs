using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MXERP.Domain;
using MXERP.Application.Abstractions.Integration.HkoTracking;
using MXERP.Application.Abstractions.Integration.Jpdb;
using MXERP.Application.Abstractions.Integration.Mddb;
using MXERP.Application.Abstractions.Integration.Oms;
using MXERP.Application.Abstractions.Locking;
using MXERP.Infrastructure.Core.Integration.HkoTracking;
using MXERP.Infrastructure.Core.Integration.Jpdb;
using MXERP.Infrastructure.Core.Integration.Mddb;
using MXERP.Infrastructure.Core.Integration.Oms;
using MXERP.Infrastructure.Core.Locking;
using Snow.DistributedLocking;
using Snow.Hangfire;
using Snow.Json;
using Snow.Modules;

namespace MXERP.Infrastructure.Core;

/// <summary>
/// 通用基础设施模块: 承载 Application Ports 的技术适配器。
/// <para>Snow 的约定注册会扫描本程序集, 标了服务生命周期特性的实现自动登记。</para>
/// </summary>
[DependsOn(typeof(DomainModule))]
[DependsOn(typeof(SnowJsonModule))]
[DependsOn(typeof(SnowDistributedLockingModule))]
[DependsOn(typeof(SnowHangfireModule))]
public sealed class InfrastructureCoreModule : SnowModule
{
    /// <inheritdoc />
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 分布式锁 AOP: 标了 [DistributedLock] 的处理器由 DistributedLockInterceptor 代理。
        // Snow 会在全部模块注册完成后统一执行 OnRegistered 回调, 因此这里能覆盖 Application 的处理器。
        context.Services.OnRegistered(registration =>
        {
            if (DistributedLockAttribute.ShouldIntercept(registration.ImplementationType))
            {
                registration.Interceptors.Add<DistributedLockInterceptor>();
            }
        });

        // 外部系统 HTTP 客户端(对应 Java 侧 @ImportHttpServices + *HttpApi 接口)。
        // Snow 0.1.0 已删声明式代理: typed client + SnowHttpClient, 按 HttpClient:Clients:<名字> 配基地址与超时。
        RegisterHttpServiceClient<IHkoTrackingClient, HkoTrackingClient>(context, "HkoTracking");
        RegisterHttpServiceClient<IJpdbClient, JpdbClient>(context, "Jpdb");
        RegisterHttpServiceClient<IMddb65102Client, Mddb65102Client>(context, "Mddb65102");
        RegisterHttpServiceClient<IMddb65127Client, Mddb65127Client>(context, "Mddb65127");
        RegisterHttpServiceClient<IOmsClient, OmsClient>(context, "Oms");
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
