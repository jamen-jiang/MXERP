using MXERP.Application.LeaveStockBatches.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockBatchItems.Queries;

/// <summary>
/// 出库批次项分页响应: 出库批次项按 销售产品/客人产品/产品/仓库 分组汇总 + 所属出库批次上下文
/// </summary>
public sealed class LeaveStockBatchItemExpandedDto : AuditedEntityDto
{
    /// <summary>
    /// 唯一键
    /// </summary>
    public string UniqueKey { get; set; } = string.Empty;

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 出库计划Id(可空)
    /// </summary>
    public long? LeaveStockPlanId { get; set; }

    /// <summary>
    /// 采购批次Id(可空)
    /// </summary>
    public long? PurchaseBatchId { get; set; }

    /// <summary>
    /// 采购批次号(可空)
    /// </summary>
    public string? PurchaseBatchNumber { get; set; }

    /// <summary>
    /// 关联类型
    /// </summary>
    public string RelationType { get; set; } = string.Empty;

    /// <summary>
    /// 关联Id
    /// </summary>
    public long RelationId { get; set; }

    /// <summary>
    /// 关联项Id(可空)
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联号
    /// </summary>
    public string RelationNumber { get; set; } = string.Empty;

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
    /// 是否打印
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// 打印人Id(可空)
    /// </summary>
    public long? PrinterId { get; set; }

    /// <summary>
    /// 打印人(可空)
    /// </summary>
    public string? Printer { get; set; }

    /// <summary>
    /// 打印时间(可空)
    /// </summary>
    public DateTime? PrintedTime { get; set; }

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
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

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
    /// 出库数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 开单数量
    /// </summary>
    public double BillingQty { get; set; }

    /// <summary>
    /// 出库批次明细汇总列表
    /// </summary>
    public List<LeaveStockBatchItemDto> SkuInfos { get; set; } = [];

    /// <summary>
    /// 工序列表
    /// </summary>
    public List<LeaveStockBatchWorkStepDto> LeaveStockBatchWorkSteps { get; set; } = [];

    /// <summary>
    /// 跟踪列表
    /// </summary>
    public List<LeaveStockBatchTrackingDto> LeaveStockBatchTrackings { get; set; } = [];

    /// <summary>
    /// 当前跟踪记录(按创建时间取最后一条)
    /// </summary>
    public LeaveStockBatchTrackingDto? CurrentLeaveStockBatchTracking =>
        LeaveStockBatchTrackings.OrderBy(x => x.CreationTime).LastOrDefault();

    /// <summary>
    /// 工序Id列表
    /// </summary>
    public List<long> WorkStepIds => LeaveStockBatchWorkSteps.Select(x => x.WorkStepId).ToList();
}
