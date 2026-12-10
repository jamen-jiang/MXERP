using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// SpecAttributeVO 与 JSON 字符串互转的 EF 映射扩展
/// </summary>
public static class SpecAttributeVOJsonExtensions
{
    /// <summary>
    /// 只按属性名(PascalCase)序列化: Sph/Cyl/EyeType/Diameter/Base/Add, 空字段不写出。
    /// <para>历史数据键名是 SPH/CYL(大写), 读时靠 PropertyNameCaseInsensitive 兼容;
    /// 新写入统一 PascalCase, 由 06 号脚本把历史键名归一。</para>
    /// </summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>
    /// 值对象不可变且已按属性判等, 直接复用, 不做序列化比较
    /// </summary>
    private static readonly ValueComparer<SpecAttributeVO?> Comparer = new(
        (a, b) => a == null ? b == null : a.Equals(b),
        v => v == null ? 0 : v.GetHashCode(),
        v => v);

    /// <summary>
    /// 配置属性以 JSON 字符串存储, 并设置值比较器
    /// </summary>
    /// <param name="propertyBuilder">属性构建器</param>
    /// <returns>属性构建器</returns>
    public static PropertyBuilder<SpecAttributeVO?> HasSpecAttributeVOJsonConversion(this PropertyBuilder<SpecAttributeVO?> propertyBuilder)
    {
        return propertyBuilder.HasJsonConversion(Options, Comparer);
    }
}
