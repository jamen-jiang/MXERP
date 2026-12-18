using System.ComponentModel;

namespace MXERP.Domain.SalesForecasts;

/// <summary>
/// 销售预估状态枚举(以编码字符串存储)
/// </summary>
public enum SalesForecastStatusEnum
{
    /// <summary>
    /// 待提交
    /// </summary>
    [Description("待提交")]
    Pending,

    /// <summary>
    /// 已提交
    /// </summary>
    [Description("已提交")]
    Submitted,

    /// <summary>
    /// 已完成
    /// </summary>
    [Description("已完成")]
    Finished,

    /// <summary>
    /// 已取消
    /// </summary>
    [Description("已取消")]
    Canceled
}
