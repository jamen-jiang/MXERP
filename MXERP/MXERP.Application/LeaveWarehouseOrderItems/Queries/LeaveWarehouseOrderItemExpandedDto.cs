using Snow.Application.Dtos;

namespace MXERP.Application.LeaveWarehouseOrderItems.Queries;

/// <summary>
/// 出仓单项分页响应: 与 Java 侧 LeaveWarehouseOrderItemQueryResponse 字段一致
/// </summary>
public sealed class LeaveWarehouseOrderItemExpandedDto : AuditedEntityDto
{
    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long LeaveWarehouseOrderId { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 出仓单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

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
    /// 客户组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组代码(可空)
    /// </summary>
    public string? CustomerGroupCode { get; set; }

    /// <summary>
    /// 客户组名称(可空)
    /// </summary>
    public string? CustomerGroupName { get; set; }

    /// <summary>
    /// 发货公司Id
    /// </summary>
    public long SendCompanyId { get; set; }

    /// <summary>
    /// 发货公司代码(可空)
    /// </summary>
    public string? SendCompanyCode { get; set; }

    /// <summary>
    /// 发货公司名称(可空)
    /// </summary>
    public string? SendCompanyName { get; set; }

    /// <summary>
    /// 发货人(可空)
    /// </summary>
    public string? Sender { get; set; }

    /// <summary>
    /// 发货人电话(可空)
    /// </summary>
    public string? SenderTelephone { get; set; }

    /// <summary>
    /// 发货地区(可空)
    /// </summary>
    public string? SendArea { get; set; }

    /// <summary>
    /// 发货地址(可空)
    /// </summary>
    public string? SendAddress { get; set; }

    /// <summary>
    /// 收货公司Id
    /// </summary>
    public long DeliveryCompanyId { get; set; }

    /// <summary>
    /// 收货公司代码(可空)
    /// </summary>
    public string? DeliveryCompanyCode { get; set; }

    /// <summary>
    /// 收货公司名称(可空)
    /// </summary>
    public string? DeliveryCompanyName { get; set; }

    /// <summary>
    /// 收货人(可空)
    /// </summary>
    public string? Deliveryer { get; set; }

    /// <summary>
    /// 收货人电话(可空)
    /// </summary>
    public string? DeliveryerTelephone { get; set; }

    /// <summary>
    /// 收货地区(可空)
    /// </summary>
    public string? DeliveryArea { get; set; }

    /// <summary>
    /// 收货地址(可空)
    /// </summary>
    public string? DeliveryAddress { get; set; }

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
    /// 出仓数量(可空)
    /// </summary>
    public double? Qty { get; set; }

    /// <summary>
    /// 单价(可空)
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// 币种代码(可空)
    /// </summary>
    public string? CurrencyCode { get; set; }

    /// <summary>
    /// 是否打印
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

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
    /// 对账单号(计算属性: 客户组代码 + "-" + 创建时间 yyMM)
    /// </summary>
    public string StatementNumber =>
        (CustomerGroupCode ?? string.Empty) + "-" + CreationTime.ToString("yyMM");

    /// <summary>
    /// 开票金额(计算属性: 出仓数量 * 单价)
    /// </summary>
    public decimal Money =>
        Qty is null || Price is null ? decimal.Zero : (decimal)Qty.Value * Price.Value;
}
