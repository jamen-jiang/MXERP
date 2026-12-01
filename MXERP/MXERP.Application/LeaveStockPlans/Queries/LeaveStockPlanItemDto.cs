using MXERP.Application.Common.Contracts;

namespace MXERP.Application.LeaveStockPlans.Queries;

/// <summary>
/// 出库计划项响应
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockPlanItemResponse(extends SkuInfoResponse)。
/// </remarks>
public sealed class LeaveStockPlanItemDto : SkuInfoDto
{
    /// <summary>
    /// 出库计划Id
    /// </summary>
    public long? LeaveStockPlanId { get; set; }

    /// <summary>
    /// 关联项Id
    /// </summary>
    public long RelationItemId { get; set; }

    /// <summary>
    /// 客人产品Id
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 客人产品代码
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long? BrandId { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string? BrandName { get; set; }
}
