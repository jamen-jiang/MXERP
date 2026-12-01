using BrandEntity = MXERP.Domain.Brands.Brand;
using BulkOrderEntity = MXERP.Domain.BulkOrders.BulkOrder;
using BulkOrderItemEntity = MXERP.Domain.BulkOrderItems.BulkOrderItem;
using CompanyEntity = MXERP.Domain.Companies.Company;
using CustomerSpuEntity = MXERP.Domain.CustomersSpus.CustomerSpu;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using StoreEntity = MXERP.Domain.Stores.Store;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项视图查询载体: 订单项 + 批量订单 + 门店 + 公司 + 销售产品 + 客人产品 + 品牌 + 产品 + 供应商 + 仓库
/// </summary>
public sealed class BulkOrderItemViewShape
{
    /// <summary>
    /// 批量订单项
    /// </summary>
    public BulkOrderItemEntity Item { get; set; } = null!;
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
    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }
    /// <summary>
    /// 客人产品(可空)
    /// </summary>
    public CustomerSpuEntity? CustomerSpu { get; set; }
    /// <summary>
    /// 品牌(可空)
    /// </summary>
    public BrandEntity? Brand { get; set; }
    /// <summary>
    /// 产品(可空)
    /// </summary>
    public SpuEntity? Spu { get; set; }
    /// <summary>
    /// 供应商(可空)
    /// </summary>
    public SupplierEntity? Supplier { get; set; }
    /// <summary>
    /// 仓库(可空)
    /// </summary>
    public WarehouseEntity? Warehouse { get; set; }
}
