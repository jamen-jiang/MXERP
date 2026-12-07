using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Warehouses;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次联表投影(主表 + 首条明细 + 部门/门店/公司/销售产品/客人产品/产品/仓库)
/// </summary>
public sealed class LeaveStockBatchJoinShape
{
    /// <summary>
    /// 出库批次
    /// </summary>
    public LeaveStockBatch Batch { get; set; } = null!;

    /// <summary>
    /// 首条明细
    /// </summary>
    public LeaveStockBatchItem? FirstItem { get; set; }

    /// <summary>
    /// 部门
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 门店
    /// </summary>
    public Store? Store { get; set; }

    /// <summary>
    /// 公司
    /// </summary>
    public Company? Company { get; set; }

    /// <summary>
    /// 销售产品
    /// </summary>
    public SalesSpu? SalesSpu { get; set; }

    /// <summary>
    /// 客人产品
    /// </summary>
    public CustomerSpu? CustomerSpu { get; set; }

    /// <summary>
    /// 产品
    /// </summary>
    public Spu? Spu { get; set; }

    /// <summary>
    /// 仓库
    /// </summary>
    public Warehouse? Warehouse { get; set; }
}
