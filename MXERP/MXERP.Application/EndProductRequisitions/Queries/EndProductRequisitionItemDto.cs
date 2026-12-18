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
    /// 6个月合计
    /// </summary>
    public double TotalQty { get; set; }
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
