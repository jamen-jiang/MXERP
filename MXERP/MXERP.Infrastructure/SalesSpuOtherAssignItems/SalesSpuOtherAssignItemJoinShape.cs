using SalesSpuOtherAssignItemEntity = MXERP.Domain.SalesSpuOtherAssignItems.SalesSpuOtherAssignItem;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using CompanyEntity = MXERP.Domain.Companies.Company;
using SpuEntity = MXERP.Domain.Spus.Spu;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Infrastructure.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项联表查询结果
/// </summary>
public sealed class SalesSpuOtherAssignItemJoinShape
{
    /// <summary>
    /// 销售产品其他分配项
    /// </summary>
    public SalesSpuOtherAssignItemEntity SalesSpuOtherAssignItem { get; set; } = default!;

    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 公司(可空)
    /// </summary>
    public CompanyEntity? Company { get; set; }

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
