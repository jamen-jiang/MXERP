using MXERP.Application.Common.Contracts;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 采购批次项响应: 对应 Java 侧 PurchaseBatchItemResponse
/// </summary>
/// <remarks>
/// 继承 <see cref="SkuInfoDto"/> 复用产品/供应商/仓库/数量等摊平字段;
/// 欠数(OweQty)、待出货数量(PendingLeaveStockQty)、可出货数量(CanLeaveStockQty) 也来自基类。
/// </remarks>
public sealed class PurchaseBatchItemDto : SkuInfoDto
{
    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long PurchaseBatchId { get; set; }

    /// <summary>
    /// 关联项Id(可空)
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 销售产品包裹信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfo { get; set; }

    /// <summary>
    /// 客人镜种Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }

    /// <summary>
    /// 客人镜种代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人镜种镜袋编号(可空)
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

