using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 采购单响应: 对应 Java 侧 PurchaseOrderResponse
/// </summary>
public sealed class PurchaseOrderDto : AuditedEntityDto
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
    /// 流水号(拼接公司编码 + 仓位代码 + 年月 + 序号)
    /// </summary>
    public string SerialNumber { get; set; } = string.Empty;

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联单号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司编码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 公司简称
    /// </summary>
    public string CompanyShortName { get; set; } = string.Empty;

    /// <summary>
    /// 公司电话
    /// </summary>
    public string CompanyTelephone { get; set; } = string.Empty;

    /// <summary>
    /// 公司传真
    /// </summary>
    public string CompanyFax { get; set; } = string.Empty;

    /// <summary>
    /// 公司地址
    /// </summary>
    public string CompanyAddress { get; set; } = string.Empty;

    /// <summary>
    /// 仓位Id(可空)
    /// </summary>
    public long? PositionId { get; set; }

    /// <summary>
    /// 仓位分类(可空)
    /// </summary>
    public string? PositionCategory { get; set; }

    /// <summary>
    /// 仓位代码(可空, 按产品类型取成品或半成品代码)
    /// </summary>
    public string? PositionCode { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 供应商编码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 供应商电话(可空)
    /// </summary>
    public string? SupplierTelephone { get; set; }

    /// <summary>
    /// 供应商传真(可空)
    /// </summary>
    public string? SupplierFax { get; set; }

    /// <summary>
    /// 供应商联系人(可空)
    /// </summary>
    public string? SupplierContactPerson { get; set; }

    /// <summary>
    /// 供应商地址(可空)
    /// </summary>
    public string? SupplierAddress { get; set; }

    /// <summary>
    /// 产品汇总(产品编码|仓库编码, 用 " , " 连接)
    /// </summary>
    public string SkuItems { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 入库数量(可空)
    /// </summary>
    public double? EnterStockQty { get; set; }

    /// <summary>
    /// 欠数
    /// </summary>
    public double OweQty { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Money { get; set; }

    /// <summary>
    /// 支付方式(可空)
    /// </summary>
    public string? PayMode { get; set; }

    /// <summary>
    /// 送货方式(可空)
    /// </summary>
    public string? DeliveryMode { get; set; }

    /// <summary>
    /// 收货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 收货人
    /// </summary>
    public string Deliveryer { get; set; } = string.Empty;

    /// <summary>
    /// 收货人电话
    /// </summary>
    public string DeliveryerTelephone { get; set; } = string.Empty;

    /// <summary>
    /// 收货地区
    /// </summary>
    public string DeliveryArea { get; set; } = string.Empty;

    /// <summary>
    /// 收货地址
    /// </summary>
    public string DeliveryAddress { get; set; } = string.Empty;

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 用途(可空)
    /// </summary>
    public string? Purpose { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 产品项列表
    /// </summary>
    public List<PurchaseOrderItemDto> SkuInfos { get; set; } = [];

    /// <summary>
    /// 审计日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];
}
