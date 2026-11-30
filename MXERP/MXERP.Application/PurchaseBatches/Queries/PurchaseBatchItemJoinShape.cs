using BrandEntity = MXERP.Domain.Brands.Brand;
using CustomerSpuEntity = MXERP.Domain.CustomersSpus.CustomerSpu;
using PurchaseBatchItemEntity = MXERP.Domain.PurchaseBatches.PurchaseBatchItem;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using UnitEntity = MXERP.Domain.Units.Unit;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 采购批次项连表投影: 采购批次项 + 销售产品 + 客人镜种 + 品牌 + 产品 + 供应商 + 仓库 + 单位
/// </summary>
public sealed class PurchaseBatchItemJoinShape
{
    /// <summary>
    /// 采购批次项
    /// </summary>
    public PurchaseBatchItemEntity Item { get; set; } = null!;

    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 客人镜种(可空)
    /// </summary>
    public CustomerSpuEntity? CustomerSpu { get; set; }

    /// <summary>
    /// 品牌(可空, 由客人镜种的 BrandId 连出)
    /// </summary>
    public BrandEntity? Brand { get; set; }

    /// <summary>
    /// 产品(可空)
    /// </summary>
    public SpuEntity? Spu { get; set; }

    /// <summary>
    /// 供应商(可空, 由产品的 SupplierId 连出)
    /// </summary>
    public SupplierEntity? Supplier { get; set; }

    /// <summary>
    /// 仓库(可空)
    /// </summary>
    public WarehouseEntity? Warehouse { get; set; }

    /// <summary>
    /// 单位(可空, 由产品的 UnitId 连出)
    /// </summary>
    public UnitEntity? Unit { get; set; }
}

