using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次
/// </summary>
public sealed class LeaveStockBatchDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出库计划Id(可空)
    /// </summary>
    public long? LeaveStockPlanId { get; set; }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string Number { get; set; } = string.Empty;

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
    /// 销售产品包装信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfo { get; set; }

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
    /// 产品代码(可空)
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 仓库代码(可空)
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 开单片数
    /// </summary>
    public double BillingQty { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 是否打印
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 完成人(可空)
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 产品明细
    /// </summary>
    public List<LeaveStockBatchSpuDto> LeaveStockBatchSpus { get; set; } = [];

    /// <summary>
    /// 产品明细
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
    /// 操作日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];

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
