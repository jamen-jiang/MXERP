using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 销售预测产品行入参
/// </summary>
public sealed class SalesForecastItemPayload
{
    /// <summary>
    /// 销售代码
    /// </summary>
    public string SalesCode { get; set; } = string.Empty;
    /// <summary>
    /// 销售名称
    /// </summary>
    public string SalesName { get; set; } = string.Empty;
    /// <summary>
    /// 品牌代码
    /// </summary>
    public string BrandCode { get; set; } = string.Empty;
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// 第1月数量
    /// </summary>
    public double Month1Qty { get; set; }
    /// <summary>
    /// 第2月数量
    /// </summary>
    public double Month2Qty { get; set; }
    /// <summary>
    /// 第3月数量
    /// </summary>
    public double Month3Qty { get; set; }
    /// <summary>
    /// 第4月数量
    /// </summary>
    public double Month4Qty { get; set; }
    /// <summary>
    /// 第5月数量
    /// </summary>
    public double Month5Qty { get; set; }
    /// <summary>
    /// 第6月数量
    /// </summary>
    public double Month6Qty { get; set; }
}
