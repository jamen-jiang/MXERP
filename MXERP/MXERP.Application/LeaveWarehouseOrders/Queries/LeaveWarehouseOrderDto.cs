using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单响应: 与 Java 侧 LeaveWarehouseOrderResponse 字段一致
/// </summary>
public sealed class LeaveWarehouseOrderDto : AuditedEntityDto
{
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
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码(可空)
    /// </summary>
    public string? CompanyCode { get; set; }

    /// <summary>
    /// 公司名称(可空)
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// 公司账户地址(可空)
    /// </summary>
    public string? CompanyBillingAddress { get; set; }

    /// <summary>
    /// 公司支付方式(可空)
    /// </summary>
    public string? CompanyPayMode { get; set; }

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
    /// 发货人
    /// </summary>
    public string Sender { get; set; } = string.Empty;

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
    /// 收货人
    /// </summary>
    public string Deliveryer { get; set; } = string.Empty;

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
    /// 出仓数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 发票金额
    /// </summary>
    public decimal Money { get; set; }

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
    /// 标题1(可空)
    /// </summary>
    public string? Title1 { get; set; }

    /// <summary>
    /// 标题2(可空)
    /// </summary>
    public string? Title2 { get; set; }

    /// <summary>
    /// 标题3(可空)
    /// </summary>
    public string? Title3 { get; set; }

    /// <summary>
    /// 出仓单项列表
    /// </summary>
    public List<LeaveWarehouseOrderItemDto> LeaveWarehouseOrderItems { get; set; } = [];

    /// <summary>
    /// 审计日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];

    /// <summary>
    /// 对账单号: 公司代码-年月
    /// </summary>
    public string StatementNumber =>
        (CompanyCode ?? string.Empty) + "-" + CreationTime.ToString("yyMM");

    /// <summary>
    /// 创建日期文本: d-M-yyyy
    /// </summary>
    public string CreatedOnStr =>
        CreationTime.ToString("d-M-yyyy");

    /// <summary>
    /// 创建日期: FastReport 模板绑定用
    /// </summary>
    public DateTime CreatedOn => CreationTime;

    /// <summary>
    /// 打印人名称: FastReport 模板绑定用
    /// </summary>
    public string? PrinterIdName => Printer;
}
