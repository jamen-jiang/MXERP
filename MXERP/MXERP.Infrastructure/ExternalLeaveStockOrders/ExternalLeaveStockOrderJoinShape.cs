namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

using CompanyEntity = MXERP.Domain.Companies.Company;
using ExternalLeaveStockOrderEntity = MXERP.Domain.ExternalLeaveStockOrders.ExternalLeaveStockOrder;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using StoreEntity = MXERP.Domain.Stores.Store;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;

/// <summary>
/// 外部出库单联表投影(主表 + 门店/公司/销售产品/产品/供应商)
/// </summary>
public sealed class ExternalLeaveStockOrderJoinShape
{
    /// <summary>
    /// 外部出库单
    /// </summary>
    public ExternalLeaveStockOrderEntity ExternalLeaveStockOrder { get; set; } = null!;

    /// <summary>
    /// 门店
    /// </summary>
    public StoreEntity? Store { get; set; }

    /// <summary>
    /// 公司
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 销售产品
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 产品
    /// </summary>
    public SpuEntity? Spu { get; set; }

    /// <summary>
    /// 供应商
    /// </summary>
    public SupplierEntity? Supplier { get; set; }
}
