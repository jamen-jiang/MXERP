namespace MXERP.Application.SpuStocks.Queries;

/// <summary>
/// 产品库存响应: 对应 Java 侧 SpuStockResponse(按 产品+仓库 汇总)
/// </summary>
public sealed class SpuStockDto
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
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述(可空)
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 单位代码
    /// </summary>
    public string UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string WarehouseName { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 冻结库存数量
    /// </summary>
    public double FreezeQty { get; set; }

    /// <summary>
    /// 上限库存数量
    /// </summary>
    public double UpperLimitQty { get; set; }

    /// <summary>
    /// 下限库存数量
    /// </summary>
    public double LowerLimitQty { get; set; }

    /// <summary>
    /// 实际库存 = 库存 - 冻结
    /// </summary>
    public double ActualQty
    {
        get { return Qty - FreezeQty; }
    }

    /// <summary>
    /// 产品属性(含 MinSPH/MaxSPH/MinCYL/MaxCYL, 可空)
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }
}
