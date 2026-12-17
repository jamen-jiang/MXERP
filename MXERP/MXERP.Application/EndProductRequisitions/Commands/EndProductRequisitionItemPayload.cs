using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 成品备货申请明细入参
/// </summary>
public sealed class EndProductRequisitionItemPayload
{
    public string SpuCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
    public decimal Price { get; set; }
    public int MinSph { get; set; }
    public int MaxSph { get; set; }
    public int MinCyl { get; set; }
    public int MaxCyl { get; set; }
}
