using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.Common.Contracts;
using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 申购单
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseRequisitionOrderResponse。
/// </remarks>
public sealed class PurchaseRequisitionOrderDto : AuditedEntityDto
{
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 流水号
    /// </summary>
    public string SerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }

    /// <summary>
    /// 部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（可空）
    /// </summary>
    public string? DepartmentNumberCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 抽仓数量
    /// </summary>
    public double DeductQty { get; set; }

    /// <summary>
    /// 订购数量
    /// </summary>
    public double CustomizedQty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public double LeaveStockQty { get; set; }

    /// <summary>
    /// 欠交数量
    /// </summary>
    public double OweQty { get; set; }

    /// <summary>
    /// 待出库批次数量
    /// </summary>
    public double PendingLeaveStockQty { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 备注（可空）
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 是否已分配
    /// </summary>
    /// <remarks>
    /// 对应 Java 的 getIsAssign(): 数量与(抽仓+订购)差值小于 1e-9 视为已分配。
    /// </remarks>
    public bool IsAssign => Math.Abs(Qty - (DeductQty + CustomizedQty)) < 1e-9;

    /// <summary>
    /// 审核人（可空）
    /// </summary>
    public string? CheckedName => Work?.WorkLogs.FirstOrDefault(x => x.TaskName == nameof(MXERP.Domain.Works.TaskEnum.Check))?.Handler;

    /// <summary>
    /// 审核时间（可空）
    /// </summary>
    public DateTime? CheckedTime => Work?.WorkLogs.FirstOrDefault(x => x.TaskName == nameof(MXERP.Domain.Works.TaskEnum.Check))?.HandledTime;

    /// <summary>
    /// 批准人（可空）
    /// </summary>
    public string? ApprovedName => Work?.WorkLogs.FirstOrDefault(x => x.TaskName == nameof(MXERP.Domain.Works.TaskEnum.Approve))?.Handler;

    /// <summary>
    /// 批准时间（可空）
    /// </summary>
    public DateTime? ApprovedOn => Work?.WorkLogs.FirstOrDefault(x => x.TaskName == nameof(MXERP.Domain.Works.TaskEnum.Approve))?.HandledTime;

    /// <summary>
    /// 申购单项列表
    /// </summary>
    public List<PurchaseRequisitionOrderItemDto> PurchaseRequisitionOrderItems { get; set; } = [];

    /// <summary>
    /// 工作流（可空）
    /// </summary>
    public PurchaseRequisitionOrderWorkDto? Work { get; set; }

    /// <summary>
    /// 审计日志列表
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];
}

/// <summary>
/// 申购单项
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseRequisitionOrderItemResponse。
/// </remarks>
public sealed class PurchaseRequisitionOrderItemDto : SkuInfoDto
{
    /// <summary>
    /// 申购单Id
    /// </summary>
    public long PurchaseRequisitionOrderId { get; set; }

    /// <summary>
    /// 是否首次采购
    /// </summary>
    public bool IsFirst { get; set; }

    /// <summary>
    /// 周用量
    /// </summary>
    public double WeeklyUsage { get; set; }

    /// <summary>
    /// 现有库存
    /// </summary>
    public double CurrentQty { get; set; }

    /// <summary>
    /// 用途
    /// </summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>
    /// 要求交期时间
    /// </summary>
    public DateTime MustDeliveryOn { get; set; }

    /// <summary>
    /// 交货地址（可空）
    /// </summary>
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// 预计交期时间（可空）
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 备注（可空）
    /// </summary>
    public string? Remark { get; set; }
}
