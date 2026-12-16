namespace MXERP.Application.Summarys;

/// <summary>
/// 销售产品物理 SKU 视图: 通过销售产品分配项关联销售产品与物理 SKU 视图
/// </summary>
public sealed class SalesSpuSkuSummary
{
    /// <summary>
    /// 销售产品
    /// </summary>
    public SalesSpu SalesSpu { get; set; } = default!;

    /// <summary>
    /// 物理 SKU 视图
    /// </summary>
    public SkuSummary SkuSummary { get; set; } = default!;
}
