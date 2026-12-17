using Snow.Application.Dtos;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 半成品备货申请规格行 DTO
/// </summary>
public class SemiProductRequisitionItemSkuDto : EntityDto
{
    /// <summary>
    /// 毛料代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;
    /// <summary>
    /// 产品描述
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
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }
    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }
    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; set; }
    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }
}
