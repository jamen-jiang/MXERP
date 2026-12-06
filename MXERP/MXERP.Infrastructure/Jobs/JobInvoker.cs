using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 任务调用器: 通过反射调用目标服务的方法(对应 Java 侧 JobInvoker)
/// </summary>
/// <remarks>
/// <para>调度框架序列化的只能是参数, 反射对象无法序列化, 所以周期任务里只捕获 beanName/methodName 两个字符串,
/// 真正执行时由本类按名称解析服务类型、再从 DI 取实例并反射调用。</para>
/// <para>服务多为 Scoped, 因此每次执行都新建一个作用域, 避免把 Scoped 实例提升到调度线程的生命周期里。</para>
/// </remarks>
[Dependency(ServiceLifetime.Singleton)]
public sealed class JobInvoker
{
    private static readonly Lazy<Dictionary<string, Type>> ServiceTypes = new(LoadServiceTypes);

    private readonly IServiceScopeFactory _scopeFactory;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="scopeFactory">作用域工厂</param>
    public JobInvoker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// 反射调用目标方法
    /// </summary>
    /// <param name="beanName">服务名称</param>
    /// <param name="methodName">方法名</param>
    public void Invoke(string beanName, string methodName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(beanName);
        ArgumentException.ThrowIfNullOrWhiteSpace(methodName);

        try
        {
            if (!ServiceTypes.Value.TryGetValue(beanName, out Type? serviceType))
            {
                throw new InvalidOperationException($"未找到名为 {beanName} 的服务");
            }

            using IServiceScope scope = _scopeFactory.CreateScope();
            object? service = scope.ServiceProvider.GetService(serviceType);
            if (service is null)
            {
                throw new InvalidOperationException($"未找到名为 {beanName} 的服务");
            }

            MethodInfo? method = serviceType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes)
                ?? ResolveMethod(serviceType, methodName);
            if (method is null)
            {
                throw new InvalidOperationException($"服务 {beanName} 上未找到无参方法 {methodName}");
            }

            object? result = method.Invoke(service, null);
            if (result is Task task)
            {
                // 任务方法多是 async Task: 同步等待, 让异常能在调度线程上抛出并记为任务失败。
                task.GetAwaiter().GetResult();
            }
        }
        catch (Exception exception) when (exception is not InvalidOperationException)
        {
            throw new InvalidOperationException($"任务执行失败：{beanName}.{methodName}", exception);
        }
    }

    /// <summary>
    /// 兼容解析方法名: 先忽略大小写, 再兼容 C# 的 Async 后缀
    /// </summary>
    /// <remarks>
    /// 任务配置沿用 Java 侧的小驼峰方法名(如 syncRetailOrderToHkoTracking),
    /// 而 C# 侧按约定写成 SyncRetailOrderToHkoTrackingAsync, 这里做一次兜底匹配。
    /// </remarks>
    private static MethodInfo? ResolveMethod(Type serviceType, string methodName)
    {
        MethodInfo[] methods = serviceType.GetMethods(BindingFlags.Public | BindingFlags.Instance);
        foreach (MethodInfo method in methods)
        {
            if (method.GetParameters().Length > 0)
            {
                continue;
            }

            if (string.Equals(method.Name, methodName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(method.Name, methodName + "Async", StringComparison.OrdinalIgnoreCase))
            {
                return method;
            }
        }

        return null;
    }

    private static Dictionary<string, Type> LoadServiceTypes()
    {
        Dictionary<string, Type> result = new(StringComparer.OrdinalIgnoreCase);
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.IsDynamic)
            {
                continue;
            }

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                types = exception.Types.Where(x => x is not null).Select(x => x!).ToArray();
            }

            foreach (Type type in types)
            {
                if (type.IsClass && !type.IsAbstract)
                {
                    result.TryAdd(type.Name, type);
                }
            }
        }

        return result;
    }
}
