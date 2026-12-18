using System.ComponentModel;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请打嘪要求枚举
/// </summary>
public enum EndProductRequisitionEngravingEnum
{
    /// <summary>
    /// 是, 需要打嘪
    /// </summary>
    [Description("是, 需要打嘪")]
    YesEngraving,

    /// <summary>
    /// 否, 不需打嘪
    /// </summary>
    [Description("否, 不需打嘪")]
    NoEngraving,

    /// <summary>
    /// 跟鏡片原嘪
    /// </summary>
    [Description("跟鏡片原嘪")]
    OriginalEngraving
}
