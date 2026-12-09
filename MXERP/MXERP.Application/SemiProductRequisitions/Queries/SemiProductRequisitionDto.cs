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
    /// 销售预测Id
    /// </summary>
    public long SalesForecastId { get; set; }
    /// <summary>
    /// 销售预测单号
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
    /// 申请人
    /// </summary>
    public string Applicant { get; set; } = string.Empty;
    /// <summary>
    /// 申请区域/部门
    /// </summary>
    public string ApplicationRegion { get; set; } = string.Empty;
    /// <summary>
    /// 存储区域
    /// </summary>
    public string StorageRegion { get; set; } = string.Empty;
    /// <summary>
    /// 要求交货日期
    /// </summary>
    public DateTime RequestDeliveryDate { get; set; }
    /// <summary>
    /// 申请原因
    /// </summary>
    public string? ApplicationReason { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 预测数量合计
    /// </summary>
    public double TotalForecast { get; set; }
    /// <summary>
    /// 行数
    /// </summary>
    public int ItemCount { get; set; }
    /// <summary>
    /// 明细行
    /// </summary>
    public List<SemiProductRequisitionItemDto> Items { get; set; } = [];
}

/// <summary>
/// 半成品备货申请明细行 DTO
/// </summary>
public class SemiProductRequisitionItemDto : EntityDto
{
    /// <summary>
    /// 半成品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 直径
    /// </summary>
    public int Diameter { get; set; }
    /// <summary>
    /// 基弧
    /// </summary>
    public int Base { get; set; }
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
    /// 预测数量
    /// </summary>
    public double Forecast { get; set; }
    /// <summary>
    /// 申请编号
    /// </summary>
    public string RequisitionNumber { get; set; } = string.Empty;
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
}