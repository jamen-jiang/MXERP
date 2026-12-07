using System.ComponentModel;

namespace MXERP.Domain.Common.Enums;

/// <summary>
/// 存储区域枚举
/// </summary>
public enum StorageRegionEnum
{
    /// <summary>
    /// POI
    /// </summary>
    [Description("POI")]
    Poi,

    /// <summary>
    /// COL
    /// </summary>
    [Description("COL")]
    Col,

    /// <summary>
    /// TOL
    /// </summary>
    [Description("TOL")]
    Tol,

    /// <summary>
    /// ALM
    /// </summary>
    [Description("ALM")]
    Alm,

    /// <summary>
    /// BOL
    /// </summary>
    [Description("BOL")]
    Bol,

    /// <summary>
    /// VOL
    /// </summary>
    [Description("VOL")]
    Vol
}
