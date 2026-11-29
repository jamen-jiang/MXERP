using System.ComponentModel;

namespace MXERP.Domain.Common.Enums;

/// <summary>
/// 度数类型
/// </summary>
public enum DegreesTypeEnum
{
    /// <summary>
    /// 正散(+/-)
    /// </summary>
    [Description("+/-")]
    ZhengSan,

    /// <summary>
    /// 负散(-/-)
    /// </summary>
    [Description("-/-")]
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
}
