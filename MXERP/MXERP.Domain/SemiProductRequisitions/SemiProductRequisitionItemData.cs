namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细行数据
/// </summary>
public sealed record SemiProductRequisitionItemData(
    string SalesCode,
    double ForecastQty,
    IReadOnlyCollection<SemiProductRequisitionItemSkuData> Skus
);
