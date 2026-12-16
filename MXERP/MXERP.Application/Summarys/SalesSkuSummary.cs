using MXERP.Domain.SalesSkus;

namespace MXERP.Application.Summarys;

/// <summary>
/// 销售SKU视图: 销售SKU + 公司 + 销售产品
/// </summary>
public class SalesSkuSummary
{
    /// <summary>
    /// 销售SKU
    /// </summary>
    public SalesSku SalesSku { get; set; } = default!;

    /// <summary>
    /// 公司代码
    /// </summary>
    public string? CompanyCode { get; set; }

    /// <summary>
    /// 公司名称
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string? SalesSpuName { get; set; }

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 销售产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SalesSpuAttributes { get; set; }
}
