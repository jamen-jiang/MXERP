using MXERP.Domain.Brands;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次项联表结果
/// </summary>
public sealed class LeaveStockBatchItemJoinShape
{
    /// <summary>
    /// 出库批次项
    /// </summary>
    public LeaveStockBatchItem Item { get; set; } = null!;
    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpu? SalesSpu { get; set; }
    /// <summary>
    /// 客人产品(可空)
    /// </summary>
    public CustomerSpu? CustomerSpu { get; set; }
    /// <summary>
    /// 品牌(可空)
    /// </summary>
    public Brand? Brand { get; set; }
    /// <summary>
    /// 产品(可空)
    /// </summary>
    public Spu? Spu { get; set; }
    /// <summary>
    /// 供应商(可空)
    /// </summary>
    public Supplier? Supplier { get; set; }
    /// <summary>
    /// 仓库(可空)
    /// </summary>
    public Warehouse? Warehouse { get; set; }
    /// <summary>
    /// Sku(可空)
    /// </summary>
    public Sku? Sku { get; set; }
}
