using Snow.Domain.Entities;

namespace MXERP.Domain.OrderEvents;

/// <summary>
/// 订单事件项公司
/// </summary>
public class OrderEventItemCompany : DeletionAuditedEntity
{
    /// <summary>
    /// 订单事件项Id
    /// </summary>
    public long OrderEventItemId { get; private set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerGroupId { get; private set; }

    /// <summary>
    /// 构造器
    /// </summary>
    protected OrderEventItemCompany() { }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="customerGroupId">客户组Id</param>
    internal OrderEventItemCompany(long customerGroupId)
    {
        CustomerGroupId = customerGroupId;
    }
}
