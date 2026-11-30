using BrandEntity = MXERP.Domain.Brands.Brand;
using CustomerSpuEntity = MXERP.Domain.CustomersSpus.CustomerSpu;
using RetailOrderItemEntity = MXERP.Domain.RetailOrders.RetailOrderItem;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 散镜订单明细行投影(明细 + 销售产品 + 客人产品 + 品牌 + 产品 + 供应商 + 仓库)
/// </summary>
public sealed class RetailOrderItemJoinShape
{
    /// <summary>
    /// 散镜订单明细
    /// </summary>
    public RetailOrderItemEntity Item { get; set; } = null!;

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
