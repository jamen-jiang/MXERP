namespace MXERP.Domain.Common.Dtos;

/// <summary>
/// 销售预估产品行数据
/// </summary>
public sealed record SalesForecastItemData(
    string SalesCode,
    string SalesName,
    string BrandCode,
    string Type,
    double Month1Qty,
    double Month2Qty,
    double Month3Qty,
    double Month4Qty,
    double Month5Qty,
    double Month6Qty
);
