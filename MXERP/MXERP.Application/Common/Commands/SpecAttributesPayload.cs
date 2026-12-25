using System.Text.Json;
using MXERP.Domain.Common.ValueObjects;
using Snow.Exceptions;

namespace MXERP.Application.Common.Commands;

/// <summary>
/// Sku 关键属性命令入参(成品/半成品固定六字段)
/// </summary>
public sealed class SpecAttributesPayload
{
    /// <summary>
    /// SPH
    /// </summary>
    public int? Sph { get; set; }

    /// <summary>
    /// CYL
    /// </summary>
    public int? Cyl { get; set; }

    /// <summary>
    /// 眼型
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    public int? Diameter { get; set; }

    /// <summary>
    /// 基弧
    /// </summary>
    public int? Base { get; set; }

    /// <summary>
    /// 加光
    /// </summary>
    public int? Add { get; set; }

    /// <summary>
    /// 转为领域值对象
    /// </summary>
    /// <returns>关键属性值对象; 六字段全空时返回 null</returns>
    public SpecAttributeVO? ToValueObject()
    {
        return SpecAttributeVO.Create(Sph, Cyl, EyeType, Diameter, Base, Add);
    }

    /// <summary>
    /// 从导入行拆分关键/非关键属性
    /// </summary>
    /// <param name="attributes">导入行属性列</param>
    /// <param name="keyCodes">关键属性代码</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <returns>关键属性; 六字段全空时返回 null</returns>
    public static SpecAttributesPayload? FromAttributes(
        IReadOnlyDictionary<string, object?> attributes,
        IReadOnlyCollection<string> keyCodes,
        out Dictionary<string, object?> otherAttributes)
    {
        var payload = new SpecAttributesPayload();
        var keySet = new HashSet<string>(keyCodes, StringComparer.Ordinal);
        otherAttributes = new Dictionary<string, object?>(StringComparer.Ordinal);
        bool hasValue = false;
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (!keySet.Contains(pair.Key))
            {
                otherAttributes[pair.Key] = pair.Value;
                continue;
            }

            switch (pair.Key.ToUpperInvariant())
            {
                case "SPH":
                    payload.Sph = ToInt(pair.Value);
                    hasValue |= payload.Sph.HasValue;
                    break;
                case "CYL":
                    payload.Cyl = ToInt(pair.Value);
                    hasValue |= payload.Cyl.HasValue;
                    break;
                case "EYETYPE":
                    payload.EyeType = ToText(pair.Value);
                    hasValue |= payload.EyeType != null;
                    break;
                case "DIAMETER":
                    payload.Diameter = ToInt(pair.Value);
                    hasValue |= payload.Diameter.HasValue;
                    break;
                case "BASE":
                    payload.Base = ToInt(pair.Value);
                    hasValue |= payload.Base.HasValue;
                    break;
                case "ADD":
                    payload.Add = ToInt(pair.Value);
                    hasValue |= payload.Add.HasValue;
                    break;
                default:
                    throw new UserFriendlyException($"不支持的关键属性: {pair.Key}");
            }
        }

        return hasValue ? payload : null;
    }

    /// <summary>
    /// 从导入行拆分关键/非关键属性(未配置关键属性时, 六个固定代码即关键属性)
    /// </summary>
    /// <param name="attributes">导入行属性列</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <returns>关键属性; 六字段全空时返回 null</returns>
    public static SpecAttributesPayload? FromAttributes(
        IReadOnlyDictionary<string, object?> attributes,
        out Dictionary<string, object?> otherAttributes)
    {
        return FromAttributes(attributes, SpecAttributeCodes, out otherAttributes);
    }

    /// <summary>
    /// 固定关键属性代码
    /// </summary>
    private static readonly string[] SpecAttributeCodes = ["SPH", "CYL", "EYETYPE", "DIAMETER", "BASE", "ADD"];

    private static int? ToInt(object? value)
    {
        object? normalized = Normalize(value);
        if (normalized is null || normalized is string text && text.IsNullOrWhiteSpace())
        {
            return null;
        }

        return Convert.ToInt32(normalized);
    }

    private static string? ToText(object? value)
    {
        object? normalized = Normalize(value);
        return normalized?.ToString();
    }

    private static object? Normalize(object? value)
    {
        if (value is not JsonElement element)
        {
            return value;
        }

        return element.ValueKind switch
        {
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out long longValue) ? longValue : element.GetDecimal(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => element.GetRawText()
        };
    }
}
