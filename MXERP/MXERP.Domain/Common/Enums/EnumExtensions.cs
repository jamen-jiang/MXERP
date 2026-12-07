using System.ComponentModel;
using System.Reflection;
using Snow.Exceptions;

namespace MXERP.Domain.Common.Enums;

/// <summary>
/// 枚举相关扩展方法
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// 将字符串转换为枚举的名称(校验必须是枚举成员, 忽略大小写与首尾空白)
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">待转换的字符串</param>
    /// <param name="fieldName">字段名称(用于错误提示)</param>
    /// <returns>枚举成员的规范名称</returns>
    public static string ToEnumName<TEnum>(this string? value, string fieldName = "值") where TEnum : struct, Enum
    {
        string? name = Enum.GetNames<TEnum>().FirstOrDefault(n => string.Equals(n, value?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (name is null)
        {
            throw new UserFriendlyException(fieldName + "无效: " + value + "(可选值: " + string.Join("/", Enum.GetNames<TEnum>()) + ")");
        }

        return name;
    }

    /// <summary>
    /// 将字符串转换为枚举成员的描述值(校验必须匹配枚举名称或描述, 忽略大小写与首尾空白)
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">待转换的字符串</param>
    /// <param name="fieldName">字段名称(用于错误提示)</param>
    /// <returns>枚举成员的描述值</returns>
    public static string ToEnumValue<TEnum>(this string? value, string fieldName = "值") where TEnum : struct, Enum
    {
        string? trimmed = value?.Trim();
        foreach (TEnum item in Enum.GetValues<TEnum>())
        {
            if (string.Equals(item.ToString(), trimmed, StringComparison.OrdinalIgnoreCase)
                || string.Equals(item.GetEnumDescription(), trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return item.GetEnumDescription();
            }
        }

        throw new UserFriendlyException(fieldName + "无效: " + value + "(可选值: " + string.Join("/", Enum.GetValues<TEnum>().Select(x => x.GetEnumDescription())) + ")");
    }

    /// <summary>
    /// 获取枚举成员的描述值(未标注 Description 特性时返回成员名称)
    /// </summary>
    /// <typeparam name="TEnum">枚举类型</typeparam>
    /// <param name="value">枚举成员</param>
    /// <returns>描述值</returns>
    public static string GetEnumDescription<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        FieldInfo? field = typeof(TEnum).GetField(value.ToString());
        DescriptionAttribute? attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? value.ToString();
    }
}
