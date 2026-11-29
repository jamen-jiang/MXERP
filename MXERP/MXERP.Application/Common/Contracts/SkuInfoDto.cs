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
    /// 产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }

    /// <summary>
    /// Sku属性值
    /// </summary>
    public SortedDictionary<string, object?>? SkuAttributes { get; set; }

    /// <summary>
    /// 非关键属性值
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }
}
