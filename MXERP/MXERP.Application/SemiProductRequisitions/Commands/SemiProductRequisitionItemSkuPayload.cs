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
    /// <summary>
    /// 毛料代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 产品描述(可空)
    /// </summary>
    public string? SpuDescription { get; set; }
    /// <summary>
    /// 直径
    /// </summary>
    public int Diameter { get; set; }
    /// <summary>
    /// 面弯
    /// </summary>
    public int Base { get; set; }
    /// <summary>
    /// Add(加光)
    /// </summary>
    public int Add { get; set; }
    /// <summary>
    /// 眼型(RL/R/L)
    /// </summary>
    public string? EyeType { get; set; }
    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 单价
    /// </summary>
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
