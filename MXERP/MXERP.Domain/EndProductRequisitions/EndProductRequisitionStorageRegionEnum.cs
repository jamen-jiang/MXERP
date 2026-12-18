using System.ComponentModel;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请存货地区枚举
/// </summary>
public enum EndProductRequisitionStorageRegionEnum
{
    /// <summary>
    /// KT
    /// </summary>
    [Description("KT")]
    Kt,

    /// <summary>
    /// TP
    /// </summary>
    [Description("TP")]
    Tp,

    /// <summary>
    /// KS
    /// </summary>
    [Description("KS")]
    Ks,

    /// <summary>
    /// TC
    /// </summary>
    [Description("TC")]
    Tc,

    /// <summary>
    /// HKOP
    /// </summary>
    [Description("HKOP")]
    Hkop,

    /// <summary>
    /// SMD
    /// </summary>
    [Description("SMD")]
    Smd,

    /// <summary>
    /// AOS
    /// </summary>
    [Description("AOS")]
    Aos,

    /// <summary>
    /// AOT
    /// </summary>
    [Description("AOT")]
    Aot,

    /// <summary>
    /// AOM
    /// </summary>
    [Description("AOM")]
    Aom,

    /// <summary>
    /// AOV
    /// </summary>
    [Description("AOV")]
    Aov,

    /// <summary>
    /// ALM
    /// </summary>
    [Description("ALM")]
    Alm,

    /// <summary>
    /// COL
    /// </summary>
    [Description("COL")]
    Col,

    /// <summary>
    /// BOL
    /// </summary>
    [Description("BOL")]
    Bol,

    /// <summary>
    /// VOL
    /// </summary>
    [Description("VOL")]
    Vol,

    /// <summary>
    /// POI
    /// </summary>
    [Description("POI")]
    Poi
}
