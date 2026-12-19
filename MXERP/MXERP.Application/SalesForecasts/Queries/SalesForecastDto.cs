using Snow.Application.Dtos;

namespace MXERP.Application.SalesForecasts.Queries;

/// <summary>
/// 销售预估 DTO
/// </summary>
public class SalesForecastDto : AuditedEntityDto
{
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; set; }
    /// <summary>
    /// 部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;
    /// <summary>
    /// 部门编码(可空)
    /// </summary>
    public string? DepartmentNumberCode { get; set; }
    /// <summary>
    /// 部门名称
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
    /// 项目名称
    /// </summary>
    public string? ProjectName { get; set; }
    /// <summary>
    /// 销售地区
    /// </summary>
    public string SalesRegion { get; set; } = string.Empty;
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
    /// 产品行
    /// </summary>
    public List<SalesForecastItemDto> Items { get; set; } = [];
}
