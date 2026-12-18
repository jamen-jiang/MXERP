using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 采购批次响应: 对应 Java 侧 PurchaseBatchResponse
/// </summary>
/// <remarks>
/// 关联号(RelationNumber)与产品列表(SkuItems)是聚合拼接串, 由查询服务回填, 不走投影。
/// </remarks>
public sealed class PurchaseBatchDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 采购单号(可空)
    /// </summary>
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联Id(可空, 关联出库批次时取批次上的关联Id)
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 关联项Id(可空)
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联单号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 关联客户订单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 关联客户采购单号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 关联订单参考号(可空)
    /// </summary>
    public string? RelationOrderRef { get; set; }

    /// <summary>
    /// 部门Id(可空)
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 部门代码(可空)
    /// </summary>
    public string? DepartmentCode { get; set; }

    /// <summary>
    /// 部门名称(可空)
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 公司代码(可空)
    /// </summary>
    public string? CompanyCode { get; set; }

    /// <summary>
    /// 公司名称(可空)
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// 门店代码(可空)
    /// </summary>
    public string? StoreCode { get; set; }

    /// <summary>
    /// 门店名称(可空)
    /// </summary>
    public string? StoreName { get; set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组代码(可空)
    /// </summary>
    public string? CustomerGroupCode { get; set; }

    /// <summary>
    /// 客户组名称(可空)
    /// </summary>
    public string? CustomerGroupName { get; set; }

    /// <summary>
    /// 销售产品Id(可空, 取批次首项)
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码(可空)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称(可空)
    /// </summary>
    public string? SalesSpuName { get; set; }

    /// <summary>
    /// 销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 产品列表拼接串(产品代码|产品名称|仓库代码)
    /// </summary>
    public string SkuItems { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 已采购数量
    /// </summary>
    public double PurchaseQty { get; set; }

    /// <summary>
    /// 已出货数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 欠数(数量 - 已出货数量)
    /// </summary>
    public double OweQty { get; set; }

    /// <summary>
    /// 待出货数量(待处理出库批次的合计)
    /// </summary>
    public double PendingLeaveStockQty { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 产品明细
    /// </summary>
    public List<PurchaseBatchItemDto> SkuInfos { get; set; } = [];

    /// <summary>
    /// 审计日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];

    /// <summary>
    /// 可出货数量(欠数 - 待出货数量): 对应 Java 侧 getCanLeaveStockQty
    /// </summary>
    public double CanLeaveStockQty =>
        OweQty - PendingLeaveStockQty;
}
