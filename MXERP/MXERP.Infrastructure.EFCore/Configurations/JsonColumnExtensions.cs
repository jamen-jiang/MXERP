using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// JSON 字符串列与 CLR 类型互转的 EF 映射扩展
/// </summary>
public static class JsonColumnExtensions
{
    /// <summary>
    /// 配置属性以 JSON 字符串存储。
    /// <para>默认比较器按序列化结果判等, 适用于自身没有值相等语义的类型;
    /// 已有按属性判等的值对象请传入自己的比较器, 避免每次变更检测都做序列化。</para>
    /// </summary>
    /// <typeparam name="T">属性类型</typeparam>
    /// <param name="propertyBuilder">属性构建器</param>
    /// <param name="options">序列化选项</param>
    /// <param name="comparer">值比较器</param>
    /// <returns>属性构建器</returns>
    public static PropertyBuilder<T?> HasJsonConversion<T>(
        this PropertyBuilder<T?> propertyBuilder,
        JsonSerializerOptions? options = null,
        ValueComparer<T?>? comparer = null)
        where T : class
    {
        JsonSerializerOptions effectiveOptions = options ?? JsonSerializerOptions.Default;

        propertyBuilder.HasConversion(new ValueConverter<T?, string?>(
            v => v == null ? null : JsonSerializer.Serialize(v, effectiveOptions),
            v => v == null ? null : JsonSerializer.Deserialize<T>(v, effectiveOptions)));
        propertyBuilder.Metadata.SetValueComparer(comparer ?? CreateSerializedComparer<T>(effectiveOptions));
        return propertyBuilder;
    }

    /// <summary>
    /// 按序列化结果判等的比较器; 快照重新反序列化, 保证 EF 拿到独立副本
    /// </summary>
    /// <typeparam name="T">属性类型</typeparam>
    /// <param name="options">序列化选项</param>
    /// <returns>值比较器</returns>
    private static ValueComparer<T?> CreateSerializedComparer<T>(JsonSerializerOptions options)
        where T : class
    {
        return new ValueComparer<T?>(
            (a, b) => JsonSerializer.Serialize(a, options) == JsonSerializer.Serialize(b, options),
            v => v == null ? 0 : JsonSerializer.Serialize(v, options).GetHashCode(),
            v => v == null ? null : JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(v, options), options));
    }
}
