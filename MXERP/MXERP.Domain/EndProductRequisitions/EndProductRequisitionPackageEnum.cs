using System.ComponentModel;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请包装要求枚举
/// </summary>
public enum EndProductRequisitionPackageEnum
{
    /// <summary>
    /// 是, 指定包裝
    /// </summary>
    [Description("是, 指定包裝")]
    YesSpecifiedPackaging,

    /// <summary>
    /// 否, 白包即可
    /// </summary>
    [Description("否, 白包即可")]
    NoPlainPackaging,

    /// <summary>
    /// 跟公司現有包裝
    /// </summary>
    [Description("跟公司現有包裝")]
    CompanyExistingPackaging
}
