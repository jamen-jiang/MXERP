using Snow.Application.Dtos;

namespace MXERP.Application.EndProductRequisitions.Queries;

/// <summary>
/// 成品备货申请 DTO
/// </summary>
public class EndProductRequisitionDto : AuditedEntityDto
{
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>
    /// 申请部门
    /// </summary>
    public long DepartmentId { get; set; }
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
    /// 存货地区 (KT/TP/KS/TC/HKOP/SMD/AOS/AOT/AOM/AOV/ALM/COL/BOL/VOL/POI)
    /// </summary>
    public string StorageRegion { get; set; } = string.Empty;
    /// <summary>
    /// 包装要求
    /// </summary>
    public string Package { get; set; } = string.Empty;
    /// <summary>
    /// 打嘪要求
    /// </summary>
    public string Engraving { get; set; } = string.Empty;
    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; set; }
    /// <summary>
    /// 销售时间
    /// </summary>
    public DateTime LaunchTime { get; set; }
    /// <summary>
    /// 总数量
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; set; } = string.Empty;
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
    /// <summary>
    /// 明细行
    /// </summary>
    public List<EndProductRequisitionItemDto> Items { get; set; } = [];
}
