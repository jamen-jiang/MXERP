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
    public string ApplicationDepartment { get; set; } = string.Empty;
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
    /// 存储区域
    /// </summary>
    public string StorageRegion { get; set; } = string.Empty;
    /// <summary>
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; set; } = string.Empty;
    /// <summary>
    /// 包装要求
    /// </summary>
    public string Package { get; set; } = string.Empty;
    /// <summary>
    /// 打嘪要求
    /// </summary>
    public string Engraving { get; set; } = string.Empty;
    /// <summary>
    /// 要求交货日期
    /// </summary>
    public DateTime RequestDeliveryDate { get; set; }
    /// <summary>
    /// 上市日期
    /// </summary>
    public DateTime LaunchDate { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 6个月总数量
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 行数
    /// </summary>
    public int ItemCount { get; set; }
    /// <summary>
    /// 明细行
    /// </summary>
    public List<EndProductRequisitionItemDto> Items { get; set; } = [];
}

/// <summary>
/// 成品备货申请明细行 DTO
/// </summary>
public class EndProductRequisitionItemDto : EntityDto
{
    /// <summary>
    /// SPU代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 镜片描述
    /// </summary>
    public string Description { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
    /// <summary>
    /// 6个月合计
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
    public int MinSph { get; set; }
    public int MaxSph { get; set; }
    public int MinCyl { get; set; }
    public int MaxCyl { get; set; }
}