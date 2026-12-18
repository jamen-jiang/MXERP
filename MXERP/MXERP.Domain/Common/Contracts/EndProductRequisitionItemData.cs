namespace MXERP.Domain.Common.Dtos;

/// <summary>
/// 成品备货申请明细行数据
/// </summary>
public sealed record EndProductRequisitionItemData(
    string SpuCode,
    string SpuDescription,
    int MinSph,
    int MaxSph,
    int MinCyl,
    int MaxCyl,
    double Month1Qty,
    double Month2Qty,
    double Month3Qty,
    double Month4Qty,
    double Month5Qty,
    double Month6Qty,
    decimal Price
);
