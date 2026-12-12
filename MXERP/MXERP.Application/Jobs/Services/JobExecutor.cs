using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Snow.DependencyInjection;

namespace MXERP.Application.Jobs.Services;

/// <summary>
/// Hangfire 固定执行目标：按 BeanName 从 DI 解析服务，再按 MethodName 动态调用。
/// </summary>
/// <remarks>
/// 调度表达式只保存 beanName/methodName 两个字符串；每次执行创建独立作用域，避免提升 Scoped 服务的生命周期。
/// </remarks>
[SingletonService]
public sealed class JobExecutor
{
    private static readonly Lazy<Dictionary<string, Type>> ServiceTypes = new(LoadServiceTypes);

    private readonly IServiceScopeFactory _scopeFactory;

    /// <summary>
    /// 构造器
    /// </summary>
    public JobExecutor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// 从注入的服务中解析并执行指定任务。
    /// </summary>
    public async Task ExecuteAsync(string beanName, string methodName)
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
                await task;
            }
        }
        catch (Exception exception) when (exception is not InvalidOperationException)
        {
            throw new InvalidOperationException($"任务执行失败：{beanName}.{methodName}", exception);
        }
    }

    /// <summary>
    /// 兼容 Java 小驼峰方法名、C# PascalCase 和 Async 后缀。
    /// </summary>
    private static MethodInfo? ResolveMethod(Type serviceType, string methodName)
    {
        return serviceType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.GetParameters().Length == 0)
            .FirstOrDefault(x => string.Equals(x.Name, methodName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(x.Name, methodName + "Async", StringComparison.OrdinalIgnoreCase));
    }

    private static Dictionary<string, Type> LoadServiceTypes()
    {
        var result = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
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
