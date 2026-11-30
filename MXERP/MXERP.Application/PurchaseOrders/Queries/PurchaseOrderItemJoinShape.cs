using PurchaseOrderItemEntity = MXERP.Domain.PurchaseOrders.PurchaseOrderItem;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using UnitEntity = MXERP.Domain.Units.Unit;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 采购单产品项连表投影: 采购项 + 产品 + 供应商 + 仓库 + 单位
/// </summary>
public sealed class PurchaseOrderItemJoinShape
{
    /// <summary>
    /// 采购单项
    /// </summary>
    public PurchaseOrderItemEntity Item { get; set; } = null!;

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
