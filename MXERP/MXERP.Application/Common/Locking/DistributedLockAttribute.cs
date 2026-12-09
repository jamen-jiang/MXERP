using System.Globalization;
using System.Reflection;
using Snow.DynamicProxy;
using Snow.Exceptions;

namespace MXERP.Application.Common.Locking;

/// <summary>
/// 声明方法执行期间需要持有分布式锁
/// <para>与 Java 侧 <c>@DistributedLock(prefix = EntityConst.X, value = "#command.id")</c> 等价。
/// 特性只负责声明, 真正的加锁/释放由 <see cref="DistributedLockInterceptor"/> 在 Castle 代理里完成,
/// 接线在 <c>ApplicationModule</c> 的一行 <c>OnRegistered&lt;DistributedLockAttribute, DistributedLockInterceptor&gt;()</c>,
/// 业务侧只需要标特性。</para>
/// <para><see cref="Keys"/> 填方法参数名(可带点路径, 如 <c>command.Id</c>), 按路径从实参取值, 再用 <see cref="Separator"/> 拼键。</para>
/// <para>可以标在方法上, 也可以标在类/接口上(标在类或接口上等于给它的所有方法加锁)。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
public sealed class DistributedLockAttribute : System.Attribute
{
    /// <summary>
    /// 构造
    /// </summary>
    /// <param name="prefix">键前缀, 通常取实体名(如 <c>EntityConst.Company</c>); 为空时不加前缀</param>
    /// <param name="keys">参与拼键的参数路径(如 <c>command.Id</c>); 不传时默认用 <c>Id</c></param>
    public DistributedLockAttribute(string prefix, params string[] keys)
    {
        Prefix = prefix ?? string.Empty;
        Keys = keys is { Length: > 0 } ? keys : new[] { DefaultKey };
    }

    /// <summary>
    /// 默认参与拼键的参数名
    /// </summary>
    public const string DefaultKey = "Id";

    /// <summary>
    /// 键前缀
    /// </summary>
    public string Prefix { get; }

    /// <summary>
    /// 参与拼键的参数路径
    /// <para>第一段是方法参数名, 后面可以继续点出属性(如 <c>command.Id</c>)。</para>
    /// </summary>
    public string[] Keys { get; }

    /// <summary>
    /// 多个键值之间的分隔符, 默认 <c>_</c>
    /// </summary>
    public string Separator { get; set; } = "_";

    /// <summary>
    /// 等锁超时
    /// <para>默认 <see cref="System.Threading.Timeout.InfiniteTimeSpan"/>: 一直等到拿到或取消, 与 Java 侧的
    /// <c>RLock.lockInterruptibly()</c> 行为一致。设成 <see cref="TimeSpan.Zero"/> 表示只抢一次, 抢不到立刻失败。</para>
    /// </summary>
    public TimeSpan LockTimeout { get; set; } = System.Threading.Timeout.InfiniteTimeSpan;

    /// <summary>
    /// 按实参拼出锁键
    /// </summary>
    /// <param name="invocation">方法调用</param>
    /// <returns>形如 <c>Company:42</c> 的锁键</returns>
    /// <exception cref="BusinessException">参与拼键的参数取不到值</exception>
    public string BuildKey(ISnowMethodInvocation invocation)
    {
        IReadOnlyDictionary<string, object?> arguments = invocation.ArgumentsDictionary;
        string[] parts = new string[Keys.Length];

        for (int index = 0; index < Keys.Length; index++)
        {
            object value = ResolveValue(invocation, arguments, Keys[index]);

            parts[index] = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        string key = string.Join(Separator, parts);

        return Prefix.Length == 0 ? key : Prefix + ":" + key;
    }

    /// <summary>
    /// 按 <c>参数名.属性名.属性名</c> 的路径取实参里的值
    /// <para>第一段是方法参数名, 后面每段都在前一段的值上按属性/字段继续取, 于是
    /// <c>command.Id</c> 与 Java 侧的 <c>#command.id</c> 等价。</para>
    /// </summary>
    private static object ResolveValue(
        ISnowMethodInvocation invocation,
        IReadOnlyDictionary<string, object?> arguments,
        string path)
    {
        string[] segments = path.Split('.');
        string rootName = segments[0];

        if (!arguments.TryGetValue(rootName, out object? value) || value is null)
        {
            throw new UserFriendlyException(
                $"分布式锁的键参数 '{rootName}' 取不到值: {invocation.Method.DeclaringType?.Name}.{invocation.Method.Name}");
        }

        for (int index = 1; index < segments.Length; index++)
        {
            string memberName = segments[index];

            value = ResolveMember(value, memberName)
                ?? throw new UserFriendlyException(
                    $"分布式锁的键 '{path}' 取到的值为空: {value.GetType().Name}.{memberName}");
        }

        return value;
    }

    /// <summary>
    /// 在对象上按公开实例属性/字段取成员值
    /// </summary>
    private static object? ResolveMember(object target, string memberName)
    {
        Type type = target.GetType();

        PropertyInfo? property = type.GetProperty(memberName, BindingFlags.Public | BindingFlags.Instance);

        if (property is not null)
        {
            return property.GetValue(target);
        }

        FieldInfo? field = type.GetField(memberName, BindingFlags.Public | BindingFlags.Instance);

        if (field is not null)
        {
            return field.GetValue(target);
        }

        throw new UserFriendlyException($"分布式锁的键在 {type.Name} 上找不到成员 '{memberName}'。");
    }

    /// <summary>
    /// 取方法上生效的分布式锁声明
    /// <para>查找顺序与 <c>UnitOfWorkAttribute.GetAttributeOrNull</c> 一致: 方法本身 → 声明类型 → 接口方法 → 接口本身。
    /// 代理上拿到的 <see cref="MethodInfo"/> 是接口方法, 特性却常标在实现类的方法上, 所以必须回退查一遍。</para>
    /// </summary>
    /// <param name="method">方法</param>
    /// <returns>没有声明时返回 <c>null</c></returns>
    public static DistributedLockAttribute? GetAttributeOrNull(MethodInfo method)
    {
        return method.GetCustomAttribute<DistributedLockAttribute>(true)
               ?? method.DeclaringType?.GetCustomAttribute<DistributedLockAttribute>(true)
               ?? FindOnInterfaces(method);
    }

    /// <summary>
    /// 判断注册类型是否需要接分布式锁拦截器
    /// <para>类/接口上的特性, 或任意公共实例方法上的特性, 都算需要。</para>
    /// </summary>
    /// <param name="type">实现类型</param>
    /// <returns>需要拦截时返回 <c>true</c></returns>
    public static bool ShouldIntercept(Type type)
    {
        if (type.GetCustomAttribute<DistributedLockAttribute>(true) is not null)
        {
            return true;
        }

        foreach (Type contract in type.GetInterfaces())
        {
            if (contract.GetCustomAttribute<DistributedLockAttribute>(true) is not null)
            {
                return true;
            }
        }

        return type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                   .Any(method => GetAttributeOrNull(method) is not null);
    }

    private static DistributedLockAttribute? FindOnInterfaces(MethodInfo method)
    {
        Type? declaringType = method.DeclaringType;

        if (declaringType is null)
        {
            return null;
        }

        foreach (Type contract in declaringType.GetInterfaces())
        {
            MethodInfo? interfaceMethod = contract
                .GetMethods()
                .FirstOrDefault(candidate => candidate.Name == method.Name &&
                                             candidate.GetParameters().Length == method.GetParameters().Length);

            if (interfaceMethod is not null)
            {
                DistributedLockAttribute? attribute = interfaceMethod.GetCustomAttribute<DistributedLockAttribute>(true);

                if (attribute is not null)
                {
                    return attribute;
                }
            }

            DistributedLockAttribute? contractAttribute = contract.GetCustomAttribute<DistributedLockAttribute>(true);

            if (contractAttribute is not null)
            {
                return contractAttribute;
            }
        }

        return null;
    }
}
