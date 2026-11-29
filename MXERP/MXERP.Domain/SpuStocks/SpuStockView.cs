namespace MXERP.Domain.SpuStocks;

/// <summary>
/// Spu 库存视图: 按 SpuId + WarehouseId 汇总 Stock 表
/// </summary>
/// <remarks>
/// 对应数据库视图 SpuStockView(db/migration/R__create_SpuStockView.sql):
/// SELECT MAX(ProductType), SpuId, WarehouseId, SUM(Qty), SUM(FreezeQty), SUM(UpperLimitQty), SUM(LowerLimitQty)
/// FROM Stock WHERE IsDeleted = 0 GROUP BY SpuId, WarehouseId。
/// 视图没有唯一键, 所以按 keyless 实体映射, 只读不写。
/// </remarks>
public class SpuStockView
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 库存
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 冻结库存
    /// </summary>
    public double FreezeQty { get; set; }

    /// <summary>
    /// 上限库存
    /// </summary>
    public double UpperLimitQty { get; set; }

    /// <summary>
    /// 下限库存
    /// </summary>
    public double LowerLimitQty { get; set; }
}
