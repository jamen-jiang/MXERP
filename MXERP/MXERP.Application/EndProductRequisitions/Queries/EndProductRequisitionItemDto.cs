using Snow.Application.Dtos;

namespace MXERP.Application.EndProductRequisitions.Queries;

/// <summary>
/// 成品备货申请明细行 DTO
/// </summary>
public class EndProductRequisitionItemDto : EntityDto
{
    /// <summary>
    /// SPU代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 镜片描述
    /// </summary>
    public string Description { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
    /// <summary>
    /// 6个月合计
    /// </summary>
    public double TotalQty { get; set; }
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
    public int MinSph { get; set; }
    public int MaxSph { get; set; }
    public int MinCyl { get; set; }
    public int MaxCyl { get; set; }
}
