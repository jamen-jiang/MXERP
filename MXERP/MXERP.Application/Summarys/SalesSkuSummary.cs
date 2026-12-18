using MXERP.Domain.SalesSkus;

namespace MXERP.Application.Summarys;

/// <summary>
/// 销售SKU视图: 销售SKU + 客户组 + 销售产品
/// </summary>
public class SalesSkuSummary
{
    /// <summary>
    /// 销售SKU
    /// </summary>
    public SalesSku SalesSku { get; set; } = default!;

    public SalesSpu SalesSpu { get; set; } = default!;

    public CustomerGroup CustomerGroup { get; set; } = default!;
}
