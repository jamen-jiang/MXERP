using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 盘点单响应: 与 Java 侧 InventoryOrderResponse 字段一致
/// </summary>
public sealed class InventoryOrderDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 盘点单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 产品列表(由盘点单项的 产品代码|仓库代码 去重拼接而成)
    /// </summary>
    public string SkuItems { get; set; } = string.Empty;

    /// <summary>
    /// 盘点数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 盘盈数量
    /// </summary>
    public double ProfitQty { get; set; }

    /// <summary>
    /// 盘亏数量
    /// </summary>
    public double LossQty { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 完成人Id(可空)
    /// </summary>
    public long? FinishedBy { get; set; }

    /// <summary>
    /// 完成人(可空)
    /// </summary>
    public string? FinishedByName { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedOn { get; set; }

    /// <summary>
    /// 取消人Id(可空)
    /// </summary>
    public long? CanceledBy { get; set; }

    /// <summary>
    /// 取消人(可空)
    /// </summary>
    public string? CanceledByName { get; set; }

    /// <summary>
    /// 取消时间(可空)
    /// </summary>
    public DateTime? CanceledOn { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 产品列表
    /// </summary>
    public List<InventoryOrderItemDto> SkuInfos { get; set; } = [];

    /// <summary>
    /// 审计日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];
}
