using System.ComponentModel;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请状态枚举(以编码字符串存储, 审批流暂未接入)
/// </summary>
public enum EndProductRequisitionStatusEnum
{
    /// <summary>
    /// 待提交
    /// </summary>
    [Description("待提交")]
    Pending,

    /// <summary>
    /// 待审批
    /// </summary>
    [Description("待审批")]
    PendingApproval,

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
