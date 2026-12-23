using MXERP.Application.PurchaseBatches.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseBatchItems.Queries;

/// <summary>
/// 采购批次项分页响应: 采购批次项按 销售产品/客人产品/产品/仓库 分组汇总 + 所属采购批次上下文
/// </summary>
public sealed class PurchaseBatchItemExpandedDto : AuditedEntityDto
{
    /// <summary>
    /// 唯一键
    /// </summary>
    public string UniqueKey { get; set; } = string.Empty;

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long PurchaseBatchId { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 采购批次号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 采购单号(可空)
    /// </summary>
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>
    /// 采购计划Id(可空)
    /// </summary>
    public long? PurchasePlanId { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联Id(可空)
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 关联项Id(可空)
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 业务单客户单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 业务单客户PO号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 业务单公司订单编号(可空)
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
    /// 公司Id(可空)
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
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店代码(可空)
    /// </summary>
    public string? StoreCode { get; set; }

    /// <summary>
    /// 门店名称(可空)
    /// </summary>
    public string? StoreName { get; set; }

    /// <summary>
    /// 客户组Id(可空)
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
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 完成人Id(可空)
    /// </summary>
    public long? FinisherId { get; set; }

    /// <summary>
    /// 完成人(可空)
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 取消人Id(可空)
    /// </summary>
    public long? CancelerId { get; set; }

    /// <summary>
    /// 取消人(可空)
    /// </summary>
    public string? Canceler { get; set; }

    /// <summary>
    /// 取消时间(可空)
    /// </summary>
    public DateTime? CanceledTime { get; set; }

    /// <summary>
    /// 销售产品Id(可空)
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
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 品牌Id(可空)
    /// </summary>
    public long? BrandId { get; set; }

    /// <summary>
    /// 品牌代码(可空)
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称(可空)
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码(可空)
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称(可空)
    /// </summary>
    public string? SpuName { get; set; }

    /// <summary>
    /// 产品描述(可空)
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id(可空)
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 供应商代码(可空)
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称(可空)
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码(可空)
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 仓库名称(可空)
    /// </summary>
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 采购数量
    /// </summary>
    public double PurchaseQty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 欠数(数量 - 出库数量)
    /// </summary>
    public double OweQty => Qty - LeaveStockQty;

    /// <summary>
    /// 待出库数量(待处理出库批次的合计)
    /// </summary>
    public double PendingLeaveStockQty { get; set; }

    /// <summary>
    /// 可出库数量(欠数 - 待出库数量)
    /// </summary>
    public double CanLeaveStockQty => OweQty - PendingLeaveStockQty;

    /// <summary>
    /// 采购批次项明细
    /// </summary>
    public List<PurchaseBatchItemDto> SkuInfos { get; set; } = [];
}
