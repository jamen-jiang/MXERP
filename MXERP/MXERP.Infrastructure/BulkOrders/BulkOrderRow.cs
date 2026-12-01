using CompanyEntity = MXERP.Domain.Companies.Company;
using StoreEntity = MXERP.Domain.Stores.Store;
using BulkOrderEntity = MXERP.Domain.BulkOrders.BulkOrder;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单主体查询载体: 批量订单 + 门店 + 公司
/// </summary>
public sealed class BulkOrderRow
{
    /// <summary>
    /// 批量订单
    /// </summary>
    public BulkOrderEntity BulkOrder { get; set; } = null!;
    /// <summary>
    /// 门店(可空)
    /// </summary>
    public StoreEntity? Store { get; set; }
    /// <summary>
    /// 公司(可空)
    /// </summary>
    public CompanyEntity? Company { get; set; }
}
