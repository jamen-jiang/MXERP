using CompanyEntity = MXERP.Domain.Companies.Company;
using PositionEntity = MXERP.Domain.Positions.Position;
using PurchaseOrderEntity = MXERP.Domain.PurchaseOrders.PurchaseOrder;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 采购单连表投影: 采购单 + 仓位 + 公司 + 供应商
/// </summary>
/// <remarks>
/// 对应 Java 侧 <c>PurchaseOrderQueryMapper.xml</c> 的 From 片段(三个 LEFT JOIN)。
/// 流水号里的序号是相关子查询, 无法翻译成 LINQ, 改由查询服务在内存里算。
/// </remarks>
public sealed class PurchaseOrderJoinShape
{
    /// <summary>
    /// 采购单
    /// </summary>
    public PurchaseOrderEntity PurchaseOrder { get; set; } = null!;

    /// <summary>
    /// 仓位(可空)
    /// </summary>
    public PositionEntity? Position { get; set; }

    /// <summary>
    /// 公司(可空)
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 供应商(可空)
    /// </summary>
    public SupplierEntity? Supplier { get; set; }
}
