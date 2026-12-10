namespace MXERP.Application.Common.Contracts;

/// <summary>
/// Sku 信息载体: 查询结果里把 Spu/Sku/供应商/仓库的常用字段摊平
/// </summary>
/// <remarks>
/// 对应 Java 侧 common/contract/SkuInfoResponse。
/// 只保留当前已迁移查询真正会填的字段; 未填的库存派生字段后续按需补。
/// </remarks>
public class SkuInfoDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 销售SkuId
    /// </summary>
    public long? SalesSkuId { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string? SalesSpuName { get; set; }

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// SkuId
    /// </summary>
    public long? SkuId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string? SpuName { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商旧代码
    /// </summary>
    public string? SupplierOldCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 冻结库存数量
    /// </summary>
    public double? FreezeQty { get; set; }

    /// <summary>
    /// 上限库存数量
    /// </summary>
    public double? UpperLimitQty { get; set; }

    /// <summary>
    /// 下限库存数量
    /// </summary>
    public double? LowerLimitQty { get; set; }

    /// <summary>
    /// 已入库数量
    /// </summary>
    public double? EnterStockQty { get; set; }

    /// <summary>
    /// 已出货数量
    /// </summary>
    public double? LeaveStockQty { get; set; }

    /// <summary>
    /// 已采购数量
    /// </summary>
    public double? PurchaseQty { get; set; }

    /// <summary>
    /// 盘盈数量
    /// </summary>
    public double? ProfitQty { get; set; }

    /// <summary>
    /// 盘亏数量
    /// </summary>
    public double? LossQty { get; set; }

    /// <summary>
    /// 抽仓数量
    /// </summary>
    public double? DeductQty { get; set; }

    /// <summary>
    /// 订购数量
    /// </summary>
    public double? CustomizedQty { get; set; }

    /// <summary>
    /// 欠数
    /// </summary>
    public double? OweQty { get; set; }

    /// <summary>
    /// 实际库存
    /// </summary>
    public double? ActualQty { get; set; }

    /// <summary>
    /// 冲销数量
    /// </summary>
    public double? ReversalQty { get; set; }

    /// <summary>
    /// 待出货数量
    /// </summary>
    public double? PendingLeaveStockQty { get; set; }

    /// <summary>
    /// 可出货数量
    /// </summary>
    public double? CanLeaveStockQty { get; set; }

    /// <summary>
    /// 产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }

    /// <summary>
    /// Sku属性值
    /// </summary>
    public SpecAttributesDto? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性值
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 复制当前明细并改写产品归属
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="spuId">产品Id</param>
    /// <returns>改写后的明细</returns>
    public SkuInfoDto WithProduct(long? salesSpuId, long? spuId)
    {
        SkuInfoDto clone = (SkuInfoDto)MemberwiseClone();
        clone.SalesSpuId = salesSpuId;
        clone.SpuId = spuId;
        return clone;
    }
}
