using System.ComponentModel;
using Snow.Exceptions;

namespace MXERP.Domain.Common.Enums;

/// <summary>
/// 度数类型的字符串表示: DB 列、接口参数与报表模板都按它落字面量, 是唯一来源
/// </summary>
public static class DegreesTypeText
{
    /// <summary>
    /// 正散(+/-)
    /// </summary>
    public const string ZhengSan = "+/-";

    /// <summary>
    /// 负散(-/-)
    /// </summary>
    public const string FuSan = "-/-";
}

/// <summary>
/// 度数类型
/// </summary>
public enum DegreesTypeEnum
{
    /// <summary>
    /// 正散(+/-)
    /// </summary>
    [Description(DegreesTypeText.ZhengSan)]
    ZhengSan,

    /// <summary>
    /// 负散(-/-)
    /// </summary>
    [Description(DegreesTypeText.FuSan)]
    FuSan
}

/// <summary>
/// 度数类型枚举扩展
/// </summary>
public static class DegreesTypeEnumExtensions
{
    /// <summary>
    /// 根据 SPH 判定度数类型(SPH 大于 0 为正散 +/-, 否则为负散 -/-)
    /// </summary>
    /// <param name="sph">球镜度数</param>
    /// <returns>度数类型</returns>
    public static DegreesTypeEnum FromSph(int sph)
    {
        return sph > 0 ? DegreesTypeEnum.ZhengSan : DegreesTypeEnum.FuSan;
    }

    /// <summary>
    /// 把落库/入参的度数类型文本解析回枚举(精确匹配 +/- 与 -/-)
    /// </summary>
    /// <param name="value">度数类型文本</param>
    /// <returns>度数类型</returns>
    public static DegreesTypeEnum FromValue(string? value)
    {
        return value?.Trim() switch
        {
            DegreesTypeText.ZhengSan => DegreesTypeEnum.ZhengSan,
            DegreesTypeText.FuSan => DegreesTypeEnum.FuSan,
            _ => throw new UserFriendlyException($"度数类型无效: {value}(可选值: {DegreesTypeText.ZhengSan}/{DegreesTypeText.FuSan})"),
        };
    }

    /// <summary>
    /// 转成落库/落模板的字符串(+/-, -/-)
    /// </summary>
    /// <param name="value">度数类型</param>
    /// <returns>度数类型文本</returns>
    public static string ToValue(this DegreesTypeEnum value)
    {
        return value.GetEnumDescription();
    }

    /// <summary>
    /// sheet 名后缀: 正散 "+", 负散 "-"
    /// </summary>
    /// <param name="value">度数类型</param>
    /// <returns>单个字符后缀</returns>
    public static string ToSuffix(this DegreesTypeEnum value)
    {
        return value == DegreesTypeEnum.FuSan ? "-" : "+";
    }
}
