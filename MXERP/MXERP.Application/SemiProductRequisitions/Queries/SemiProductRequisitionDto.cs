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
    /// 客户组Id
    /// </summary>
    public long CustomerId { get; set; }
    /// <summary>
    /// 客户组代码(CustomerGroup.Code)
    /// </summary>
    public string? CustomerCode { get; set; }
    /// <summary>
    /// 客户组名称(CustomerGroup.Name)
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
    /// 申请部门
    /// </summary>
    public long ApplicationDepartmentId { get; set; }
    /// <summary>
    /// 申请人Id
    /// </summary>
    public long ApplicantId { get; set; }
    /// <summary>
    /// 申请人
    /// </summary>
    public string Applicant { get; set; } = string.Empty;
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
    /// 明细行
    /// </summary>
    public List<SemiProductRequisitionItemDto> Items { get; set; } = [];
}
