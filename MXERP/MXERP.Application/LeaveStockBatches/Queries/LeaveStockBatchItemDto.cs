using MXERP.Application.Common.Contracts;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次产品明细
/// </summary>
public sealed class LeaveStockBatchItemDto : SkuInfoDto
{
    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; set; }
    /// <summary>
    /// 关联项Id
    /// </summary>
    public long RelationItemId { get; set; }
    /// <summary>
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }
    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }
    /// <summary>
    /// 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }
    /// <summary>
    /// 品牌Id(可空)
    /// </summary>
    public long? BrandId { get; set; }
    /// <summary>
    /// 品牌代码(可空)
    /// </summary>
    public string? BrandCode { get; set; }
    /// <summary>
    /// 品牌名称(可空)
    /// </summary>
    public string? BrandName { get; set; }
}
