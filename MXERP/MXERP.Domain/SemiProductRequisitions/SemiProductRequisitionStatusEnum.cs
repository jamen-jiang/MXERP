using System.ComponentModel;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请状态枚举(以编码字符串存储, 审批流暂未接入)
/// </summary>
public enum SemiProductRequisitionStatusEnum
{
    /// <summary>
    /// 待提交
    /// </summary>
    [Description("待提交")]
    Pending,

    /// <summary>
    /// 待报价(仅 POI)
    /// </summary>
    [Description("待报价")]
    PendingForPriceInformation,

    /// <summary>
    /// 已提交
    /// </summary>
    [Description("已提交")]
    Submitted,

    /// <summary>
    /// 已批准
    /// </summary>
    [Description("已批准")]
    Approved,

    /// <summary>
    /// 已取消
    /// </summary>
    [Description("已取消")]
    Canceled
}
