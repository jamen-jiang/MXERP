using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Commands;

/// <summary>
/// 半成品备货申请明细行入参(按销售代码聚合)
/// </summary>
public sealed class SemiProductRequisitionItemPayload
{
    /// <summary>
    /// 销售代码(手填)
    /// </summary>
    public string SalesCode { get; set; } = string.Empty;
    /// <summary>
    /// 预估数量(自销售预估带出的参考值)
    /// </summary>
    public double ForecastQty { get; set; }
    /// <summary>
    /// 规格行列表
    /// </summary>
    public List<SemiProductRequisitionItemSkuPayload> Skus { get; set; } = [];

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    public List<SemiProductRequisitionItemSkuData> ToSkuData()
    {
        return Skus.Select(x => x.ToData()).ToList();
    }

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    public SemiProductRequisitionItemData ToData()
    {
        return new SemiProductRequisitionItemData(SalesCode, ForecastQty, ToSkuData());
    }
}
