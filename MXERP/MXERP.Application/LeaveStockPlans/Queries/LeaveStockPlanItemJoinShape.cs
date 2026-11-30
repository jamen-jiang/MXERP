using MXERP.Domain.Brands;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;

namespace MXERP.Application.LeaveStockPlans.Queries;

/// <summary>
/// 出库计划项查询的中间形状: 计划项左连接客人产品/品牌/销售产品/产品/供应商/仓库
/// <para>对应 Java 侧 LeaveStockPlanItemQueryMapper.xml 的 From 片段(六个 LEFT JOIN)。</para>
/// <para>注意品牌与供应商都不是从计划项直接连出去的: 品牌连的是<b>客人产品</b>的 BrandId,
/// 供应商连的是<b>产品</b>的 SupplierId, 与 Java 一致。</para>
/// </summary>
public sealed class LeaveStockPlanItemJoinShape
{
    /// <summary>
    /// 出库计划项
    /// </summary>
    public LeaveStockPlanItem Item { get; set; } = null!;

    /// <summary>
    /// 客人产品(可空)
    /// </summary>
    public CustomerSpu? CustomerSpu { get; set; }

    /// <summary>
    /// 品牌(可空): 由客人产品的 BrandId 连出
    /// </summary>
    public Brand? Brand { get; set; }

    /// <summary>
    /// 销售产品(可空)
    /// </summary>
    public SalesSpu? SalesSpu { get; set; }

    /// <summary>
    /// 产品(可空)
    /// </summary>
    public Spu? Spu { get; set; }

    /// <summary>
    /// 供应商(可空): 由产品的 SupplierId 连出
    /// </summary>
    public Supplier? Supplier { get; set; }

    /// <summary>
    /// 仓库(可空)
    /// </summary>
    public Warehouse? Warehouse { get; set; }
}
