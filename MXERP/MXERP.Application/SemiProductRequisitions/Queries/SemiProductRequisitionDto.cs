using Snow.Application.Dtos;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 半成品备货申请 DTO
/// </summary>
public class SemiProductRequisitionDto : AuditedEntityDto
{
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long SalesForecastId { get; set; }
    /// <summary>
    /// 销售预估单号
    /// </summary>
    public string? SalesForecastNumber { get; set; }
    /// <summary>
    /// 客户Id
    /// </summary>
    public long CustomerId { get; set; }
    /// <summary>
    /// 客户代码
    /// </summary>
    public string? CustomerCode { get; set; }
    /// <summary>
    /// 客户名称
    /// </summary>
    public string? CustomerName { get; set; }
    /// <summary>
    /// 存货地区
    /// </summary>
    public string StorageRegion { get; set; } = string.Empty;
    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; set; }
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 预估数量
    /// </summary>
    public double ForecastQty { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 申请原因
    /// </summary>
    public string? ApplicationReason { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
    /// <summary>
    /// 申请人
    /// </summary>
    public string Applicant { get; set; } = string.Empty;
    /// <summary>
    /// 申请部门
    /// </summary>
    public long ApplicationDepartmentId { get; set; }
    /// <summary>
    /// 申请部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;
    /// <summary>
    /// 申请部门数字代码
    /// </summary>
    public string? DepartmentNumberCode { get; set; }
    /// <summary>
    /// 申请部门名称
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;
    /// <summary>
    /// 申请时间
    /// </summary>
    public DateTime ApplicationTime { get; set; }
    /// <summary>
    /// 申请数量合计
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 预估数量合计(明细行参考值合计)
    /// </summary>
    public double TotalForecastQty { get; set; }
    /// <summary>
    /// 备货数量合计(规格行预估数量 × 3)
    /// </summary>
    public double TotalRequisitionQty { get; set; }
    /// <summary>
    /// 销售代码行数
    /// </summary>
    public int ItemCount { get; set; }
    /// <summary>
    /// 明细行
    /// </summary>
    public List<SemiProductRequisitionItemDto> Items { get; set; } = [];
}

/// <summary>
/// 半成品备货申请明细行 DTO(按销售代码聚合)
/// </summary>
public class SemiProductRequisitionItemDto : EntityDto
{
    /// <summary>
    /// 销售代码
    /// </summary>
    public string SalesCode { get; set; } = string.Empty;
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 预估数量(参考值)
    /// </summary>
    public double ForecastQty { get; set; }
    /// <summary>
    /// 申请数量合计
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 规格行预估数量合计
    /// </summary>
    public double TotalForecastQty { get; set; }
    /// <summary>
    /// 规格行备货数量合计
    /// </summary>
    public double TotalRequisitionQty { get; set; }
    /// <summary>
    /// 规格行
    /// </summary>
    public List<SemiProductRequisitionItemSkuDto> Skus { get; set; } = [];
}

/// <summary>
/// 半成品备货申请规格行 DTO
/// </summary>
public class SemiProductRequisitionItemSkuDto : EntityDto
{
    /// <summary>
    /// 毛料代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 产品描述
    /// </summary>
    public string? SpuDescription { get; set; }
    /// <summary>
    /// 直径
    /// </summary>
    public int Diameter { get; set; }
    /// <summary>
    /// 面弯
    /// </summary>
    public int Base { get; set; }
    /// <summary>
    /// Add(加光)
    /// </summary>
    public int Add { get; set; }
    /// <summary>
    /// 眼型(RL/R/L)
    /// </summary>
    public string? EyeType { get; set; }
    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }
    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }
    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
}
