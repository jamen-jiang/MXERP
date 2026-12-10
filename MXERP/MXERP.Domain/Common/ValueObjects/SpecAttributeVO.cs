using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using Snow.Domain.ValueObjects;

namespace MXERP.Domain.Common.ValueObjects;

/// <summary>
/// Sku 关键属性值对象。
/// <para>固定承载成品/半成品的六个关键属性, 空字段不输出,
/// 用于生成可读的 AttributesSignature(如 C025|CYL=-25|SPH=25)。</para>
/// </summary>
public sealed class SpecAttributeVO : ValueObject
{
    /// <summary>
    /// SPH
    /// </summary>
    [JsonPropertyName("SPH")]
    public int? Sph { get; }

    /// <summary>
    /// CYL
    /// </summary>
    [JsonPropertyName("CYL")]
    public int? Cyl { get; }

    /// <summary>
    /// 眼型
    /// </summary>
    [JsonPropertyName("EyeType")]
    public string? EyeType { get; }

    /// <summary>
    /// 直径
    /// </summary>
    [JsonPropertyName("Diameter")]
    public int? Diameter { get; }

    /// <summary>
    /// 基弧
    /// </summary>
    [JsonPropertyName("Base")]
    public int? Base { get; }

    /// <summary>
    /// 加光
    /// </summary>
    [JsonPropertyName("Add")]
    public int? Add { get; }

    [JsonConstructor]
    private SpecAttributeVO(int? sph, int? cyl, string? eyeType, int? diameter, int? @base, int? add)
    {
        Sph = sph;
        Cyl = cyl;
        EyeType = eyeType;
        Diameter = diameter;
        Base = @base;
        Add = add;
    }

    /// <summary>
    /// 成品关键属性
    /// </summary>
    /// <param name="sph">SPH</param>
    /// <param name="cyl">CYL</param>
    /// <returns>关键属性值对象</returns>
    public static SpecAttributeVO CreateEndProduct(int sph, int cyl)
    {
        return new SpecAttributeVO(sph, cyl, null, null, null, null);
    }

    /// <summary>
    /// 半成品关键属性
    /// </summary>
    /// <param name="eyeType">眼型</param>
    /// <param name="diameter">直径</param>
    /// <param name="baseValue">基弧</param>
    /// <param name="add">加光</param>
    /// <returns>关键属性值对象</returns>
    public static SpecAttributeVO CreateSemiProduct(string? eyeType, int diameter, int baseValue, int add)
    {
        return new SpecAttributeVO(null, null, eyeType, diameter, baseValue, add);
    }

    /// <summary>
    /// 构造关键属性值对象; 六个字段全空时返回 null。
    /// </summary>
    /// <param name="sph">SPH</param>
    /// <param name="cyl">CYL</param>
    /// <param name="eyeType">眼型</param>
    /// <param name="diameter">直径</param>
    /// <param name="baseValue">基弧</param>
    /// <param name="add">加光</param>
    /// <returns>关键属性值对象</returns>
    public static SpecAttributeVO? Create(int? sph, int? cyl, string? eyeType, int? diameter, int? baseValue, int? add)
    {
        if (sph is null && cyl is null && eyeType is null && diameter is null && baseValue is null && add is null)
        {
            return null;
        }

        return new SpecAttributeVO(sph, cyl, eyeType, diameter, baseValue, add);
    }

    /// <summary>
    /// 生成特征值片段; 空字段不输出, 顺序与旧字典的 Ordinal 排序一致。
    /// </summary>
    /// <returns>KEY=VALUE 串</returns>
    public string ToSignature()
    {
        return string.Join("|", EnumerateParts().Select(pair => pair.Key + "=" + Convert.ToString(pair.Value, CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// 合并到完整属性字典, 空字段跳过
    /// </summary>
    /// <param name="target">目标字典</param>
    public void AppendTo(SortedDictionary<string, object?> target)
    {
        foreach ((string key, object? value) in EnumerateParts())
        {
            target[key] = value;
        }
    }

    private IEnumerable<(string Key, object? Value)> EnumerateParts()
    {
        if (Add is not null)
        {
            yield return ("Add", Add);
        }

        if (Base is not null)
        {
            yield return ("Base", Base);
        }

        if (Cyl is not null)
        {
            yield return ("CYL", Cyl);
        }

        if (Diameter is not null)
        {
            yield return ("Diameter", Diameter);
        }

        if (EyeType is not null)
        {
            yield return ("EyeType", EyeType);
        }

        if (Sph is not null)
        {
            yield return ("SPH", Sph);
        }
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Sph;
        yield return Cyl;
        yield return EyeType;
        yield return Diameter;
        yield return Base;
        yield return Add;
    }
}
