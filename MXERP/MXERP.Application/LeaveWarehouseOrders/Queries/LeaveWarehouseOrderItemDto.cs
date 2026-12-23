namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单项响应: 与 Java 侧 LeaveWarehouseOrderItemResponse 字段一致
/// </summary>
public sealed class LeaveWarehouseOrderItemDto
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long LeaveWarehouseOrderId { get; set; }

    /// <summary>
    /// 出库批次Id(可空)
    /// </summary>
    public long? LeaveStockBatchId { get; set; }

    /// <summary>
    /// 出库批次号(可空)
    /// </summary>
    public string? LeaveStockBatchNumber { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联Id(可空)
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 关联号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 关联客户单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 关联客户PO号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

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
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码(可空)
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称(可空)
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string WarehouseName { get; set; } = string.Empty;

    /// <summary>
    /// 出仓数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 币种代码(可空)
    /// </summary>
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 金额: 数量 * 单价
    /// </summary>
    public decimal Money => (decimal)Qty * Price;
}
