namespace MXERP.Application.Common.Reports;

/// <summary>
/// 申购单打印单据行: 对应 wwwroot/Reports/PurchaseRequisitionOrderBill(.frx) 的 Bills 数据源
/// </summary>
/// <remarks>
/// 模板里明细单元格的表达式是 Bills.PurchaseRequisitionOrderItems.*, 故明细属性名必须叫 PurchaseRequisitionOrderItems。
/// </remarks>
public sealed class PurchaseRequisitionOrderBillRow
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
    /// 部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 公司电话
    /// </summary>
    public string CompanyTelephone { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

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
    /// 审核人(可空)
    /// </summary>
    public string? CheckedName { get; set; }

    /// <summary>
    /// 审核时间(可空)
    /// </summary>
    public DateTime? CheckedTime { get; set; }

    /// <summary>
    /// 批准人(可空)
    /// </summary>
    public string? ApprovedName { get; set; }

    /// <summary>
    /// 批准时间(可空)
    /// </summary>
    public DateTime? ApprovedOn { get; set; }

    /// <summary>
    /// 申购明细列表
    /// </summary>
    public List<PurchaseRequisitionOrderBillItemRow> PurchaseRequisitionOrderItems { get; set; } = [];
}

/// <summary>
/// 申购单打印单据明细行: 对应模板里 Bills.SkuInfos 数据源
/// </summary>
public sealed class PurchaseRequisitionOrderBillItemRow
{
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
    public string? Purpose { get; set; }

    /// <summary>
    /// 要求交期时间(可空)
    /// </summary>
    public DateTime? MustDeliveryOn { get; set; }

    /// <summary>
    /// 交货地址(可空)
    /// </summary>
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// 预计交期时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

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
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 产品属性列表
    /// </summary>
    public List<ReportAttributeRow> SpuAttributes { get; set; } = [];
}
