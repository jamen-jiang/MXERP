using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Application.SemiProductRequisitions.Commands;

/// <summary>
/// 半成品备货申请规格行入参
/// </summary>
public sealed class SemiProductRequisitionItemSkuPayload
{
    public string SpuCode { get; set; } = string.Empty;
    public string? SpuDescription { get; set; }
    public int Diameter { get; set; }
    public int Base { get; set; }
    public int Add { get; set; }
    public string? EyeType { get; set; }
    public long SupplierId { get; set; }
    public double Qty { get; set; }
    public decimal Price { get; set; }

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    public SemiProductRequisitionItemSkuData ToData()
    {
        return new SemiProductRequisitionItemSkuData(
            SpuCode,
            SpuDescription,
            SupplierId,
            SpecAttributeVO.CreateSemiProduct(EyeType, Diameter, Base, Add),
            Qty,
            Price);
    }
}
