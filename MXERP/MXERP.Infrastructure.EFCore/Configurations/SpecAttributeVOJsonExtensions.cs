using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// SpecAttributeVO 与 JSON 字符串互转的 EF 映射扩展
/// </summary>
public static class SpecAttributeVOJsonExtensions
{
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    private static readonly ValueConverter<SpecAttributeVO?, string?> Converter = new(
        v => Serialize(v),
        v => Deserialize(v));

    private static readonly ValueComparer<SpecAttributeVO?> Comparer = new(
        (a, b) => Serialize(a) == Serialize(b),
        v => Serialize(v) == null ? 0 : Serialize(v)!.GetHashCode(),
        v => Deserialize(Serialize(v)));

    /// <summary>
    /// 配置属性以 JSON 字符串存储, 并设置值比较器
    /// </summary>
    /// <param name="propertyBuilder">属性构建器</param>
    /// <returns>属性构建器</returns>
    public static PropertyBuilder<SpecAttributeVO?> HasSpecAttributeVOJsonConversion(this PropertyBuilder<SpecAttributeVO?> propertyBuilder)
    {
        propertyBuilder.HasConversion(Converter);
        propertyBuilder.Metadata.SetValueComparer(Comparer);
        return propertyBuilder;
    }

    private static string? Serialize(SpecAttributeVO? value)
    {
        return value == null ? null : JsonSerializer.Serialize(value, Options);
    }

    private static SpecAttributeVO? Deserialize(string? value)
    {
        return value == null ? null : JsonSerializer.Deserialize<SpecAttributeVO>(value, Options);
    }
}
