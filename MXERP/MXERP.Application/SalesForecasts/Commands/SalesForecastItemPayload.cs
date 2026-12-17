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
    public string SalesCode { get; set; } = string.Empty;
    public string SalesName { get; set; } = string.Empty;
    public string BrandCode { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
}
