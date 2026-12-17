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
    /// 客户Id
    /// </summary>
    public long CustomerId { get; set; }
    /// <summary>
    /// 客户代码(Store.Code)
    /// </summary>
    public string? CustomerCode { get; set; }
    /// <summary>
    /// 客户名称(Store.Name)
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
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>
    /// 总数量
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 产品行数
    /// </summary>
    public int ItemCount { get; set; }
    /// <summary>
    /// 产品行
    /// </summary>
    public List<SalesForecastItemDto> Items { get; set; } = [];
}

/// <summary>
/// 销售预估产品行 DTO
/// </summary>
public class SalesForecastItemDto : EntityDto
{
    /// <summary>
    /// 销售代码
    /// </summary>
    public string SalesCode { get; set; } = string.Empty;
    /// <summary>
    /// 品种名称
    /// </summary>
    public string SalesName { get; set; } = string.Empty;
    /// <summary>
    /// 品牌
    /// </summary>
    public string BrandCode { get; set; } = string.Empty;
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// 第1个月数量
    /// </summary>
    public double Month1Qty { get; set; }
    /// <summary>
    /// 第2个月数量
    /// </summary>
    public double Month2Qty { get; set; }
    /// <summary>
    /// 第3个月数量
    /// </summary>
    public double Month3Qty { get; set; }
    /// <summary>
    /// 第4个月数量
    /// </summary>
    public double Month4Qty { get; set; }
    /// <summary>
    /// 第5个月数量
    /// </summary>
    public double Month5Qty { get; set; }
    /// <summary>
    /// 第6个月数量
    /// </summary>
    public double Month6Qty { get; set; }
    /// <summary>
    /// 总计
    /// </summary>
    public double TotalQty { get; set; }
}