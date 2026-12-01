using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Spus;
using PurchaseRequisitionOrderEntity = MXERP.Domain.PurchaseRequisitionOrders.PurchaseRequisitionOrder;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 申购单查询形状: 申购单 + 部门 + 公司
/// </summary>
public sealed class PurchaseRequisitionOrderJoinShape
{
    /// <summary>
    /// 申购单
    /// </summary>
    public PurchaseRequisitionOrderEntity PurchaseRequisitionOrder { get; set; } = null!;

    /// <summary>
    /// 部门（可空）
    /// </summary>
    public Department? Department { get; set; }

    /// <summary>
    /// 公司（可空）
    /// </summary>
    public Company? Company { get; set; }
}

/// <summary>
/// 申购单项查询形状: 申购单项 + 产品 + 供应商
/// </summary>
/// <remarks>
/// 与 Java 侧 PurchaseRequisitionOrderItemQueryMapper.xml 一致: 只连产品与供应商。
/// </remarks>
public sealed class PurchaseRequisitionOrderItemJoinShape
{
    /// <summary>
    /// 申购单项
    /// </summary>
    public PurchaseRequisitionOrderItem Item { get; set; } = null!;

    /// <summary>
    /// 产品（可空）
    /// </summary>
    public Spu? Spu { get; set; }

    /// <summary>
    /// 供应商（可空）
    /// </summary>
    public Supplier? Supplier { get; set; }
}
