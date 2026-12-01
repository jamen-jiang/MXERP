using MXERP.Application.Common.Contracts;

namespace MXERP.Application.Stocks.Queries;

/// <summary>
/// 库存
/// </summary>
public sealed class StockDto : SkuInfoDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 单位编码
    /// </summary>
    public string? UnitCode { get; set; }

    /// <summary>
    /// 创建人Id
    /// </summary>
    public long CreatedBy { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string CreatedByName { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreatedOn { get; set; }

    /// <summary>
    /// 修改人Id
    /// </summary>
    public long? UpdatedBy { get; set; }

    /// <summary>
    /// 修改人
    /// </summary>
    public string? UpdatedByName { get; set; }

    /// <summary>
    /// 修改时间
    /// </summary>
    public DateTime? UpdatedOn { get; set; }

    /// <summary>
    /// 可用库存 = 库存 - 冻结库存
    /// </summary>
    public new double ActualQty => Qty - (FreezeQty ?? 0d);
}
