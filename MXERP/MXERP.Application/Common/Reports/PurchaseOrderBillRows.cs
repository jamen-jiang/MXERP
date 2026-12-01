using MXERP.Application.PurchaseOrders.Queries;

namespace MXERP.Application.Common.Reports;

/// <summary>
/// 采购单打印单据行: 对应 wwwroot/Reports/PurchaseOrderBill(.frx) 的 Bills 数据源
/// </summary>
/// <remarks>
/// 属性名与模板列名逐字一致; SkuInfos 为模板里的嵌套明细数据源。
/// </remarks>
public sealed class PurchaseOrderBillRow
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
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联单号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 公司代码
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
    /// 供应商代码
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
    /// 数量
    /// </summary>
    public double Qty { get; set; }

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
    /// 用途(可空)
    /// </summary>
    public string? Purpose { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string CreatedByName { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// 产品明细列表
    /// </summary>
    public List<PurchaseOrderBillItemRow> SkuInfos { get; set; } = [];
}

/// <summary>
/// 采购单打印单据产品行: 对应模板里 Bills.SkuInfos 数据源
/// </summary>
public sealed class PurchaseOrderBillItemRow
{
    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string SpuDescription { get; set; } = string.Empty;

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 税率
    /// </summary>
    public double TaxRate { get; set; }

    /// <summary>
    /// 打折
    /// </summary>
    public double Discount { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Money { get; set; }

    /// <summary>
    /// 产品属性列表
    /// </summary>
    public List<ReportAttributeRow> SpuAttributes { get; set; } = [];
}
