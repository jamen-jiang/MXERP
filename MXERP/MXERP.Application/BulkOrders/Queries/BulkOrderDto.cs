using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 批量订单
/// </summary>
/// <remarks>
/// 对应 Java 侧 BulkOrderResponse。
/// </remarks>
public sealed class BulkOrderDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
    /// <summary>
    /// 是否已分配(可空)
    /// </summary>
    public bool? IsAssign { get; set; }
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;
    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; set; }
    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; set; }
    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }
    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; set; }
    /// <summary>
    /// 门店代码(可空)
    /// </summary>
    public string? StoreCode { get; set; }
    /// <summary>
    /// 门店名称(可空)
    /// </summary>
    public string? StoreName { get; set; }
    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; set; }
    /// <summary>
    /// 客户分组代码(可空)
    /// </summary>
    public string? CustomerGroupCode { get; set; }
    /// <summary>
    /// 客户分组名称(可空)
    /// </summary>
    public string? CustomerGroupName { get; set; }
    /// <summary>
    /// 运输方式(可空)
    /// </summary>
    public string? TransportWay { get; set; }
    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }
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
    /// 欠数
    /// </summary>
    public double OweQty { get; set; }
    /// <summary>
    /// 待出库数量
    /// </summary>
    public double PendingLeaveStockQty { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 审核人(可空)
    /// </summary>
    public long? PasserId { get; set; }
    /// <summary>
    /// 审核人名称(可空)
    /// </summary>
    public string? Passer { get; set; }
    /// <summary>
    /// 审核时间(可空)
    /// </summary>
    public DateTime? PassedTime { get; set; }
    /// <summary>
    /// 完成人(可空)
    /// </summary>
    public long? FinisherId { get; set; }
    /// <summary>
    /// 完成人名称(可空)
    /// </summary>
    public string? Finisher { get; set; }
    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }
    /// <summary>
    /// 取消人(可空)
    /// </summary>
    public long? CancelerId { get; set; }
    /// <summary>
    /// 取消人名称(可空)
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
    /// 批量订单项列表
    /// </summary>
    public List<BulkOrderItemDto> BulkOrderItems { get; set; } = [];
    /// <summary>
    /// 操作日志列表
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];
}
