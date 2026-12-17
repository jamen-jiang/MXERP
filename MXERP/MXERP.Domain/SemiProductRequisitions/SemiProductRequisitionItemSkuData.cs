using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细规格行数据
/// </summary>
public sealed record SemiProductRequisitionItemSkuData(
    string SpuCode,
    string? SpuDescription,
    long SupplierId,
    SpecAttributeVO? SpecAttributes,
    double Qty,
    decimal Price
);
