using Snow.Application.Dtos;

namespace MXERP.Application.SalesForecasts.Queries;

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
