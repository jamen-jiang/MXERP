using MXERP.Application.Common.Contracts;

namespace MXERP.Application.Skus.Queries;

/// <summary>
/// 产品摘要(含 Sku 度数区间): 对应 Java 侧 SkuInfoService 内部 record SpuInfo
/// </summary>
public sealed class SpuSummaryDto
{
    /// <summary>
    /// 产品类型(EndProduct/SemiProduct/Accessory)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 产品代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Sku 度数区间
    /// </summary>
    public List<SkuRangeDto> Skus { get; set; } = [];
}
