using Snow.Application.Dtos;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 半成品备货申请明细行 DTO(按销售代码聚合)
/// </summary>
public class SemiProductRequisitionItemDto : EntityDto
{
    /// <summary>
    /// 销售代码
    /// </summary>
    public string SalesCode { get; set; } = string.Empty;
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 预估数量(参考值)
    /// </summary>
    public double ForecastQty { get; set; }
    /// <summary>
    /// 规格行
    /// </summary>
    public List<SemiProductRequisitionItemSkuDto> Skus { get; set; } = [];
}
