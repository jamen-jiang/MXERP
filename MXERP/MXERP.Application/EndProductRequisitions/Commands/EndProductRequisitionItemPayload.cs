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
    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 产品描述
    /// </summary>
    public string SpuDescription { get; set; } = string.Empty;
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
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
    /// <summary>
    /// 最小球镜
    /// </summary>
    public int MinSph { get; set; }
    /// <summary>
    /// 最大球镜
    /// </summary>
    public int MaxSph { get; set; }
    /// <summary>
    /// 最小柱镜
    /// </summary>
    public int MinCyl { get; set; }
    /// <summary>
    /// 最大柱镜
    /// </summary>
    public int MaxCyl { get; set; }
}
