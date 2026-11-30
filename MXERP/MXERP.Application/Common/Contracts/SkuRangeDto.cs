namespace MXERP.Application.Common.Contracts;

/// <summary>
/// Sku 度数区间载体: 与 Java 侧 basic/query/SkuRangeRecord 字段一致
/// </summary>
/// <remarks>
/// 成品度数矩阵导出要先知道某个产品有哪些 SPH/CYL 组合(取 Sku.KeyAttributes),
/// 再按区间逐 25 度铺格, 所以这里单独给一个只含度数相关字段的载体。
/// </remarks>
public sealed class SkuRangeDto
{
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
    /// 关键属性值(含 SPH/CYL)
    /// </summary>
    public SortedDictionary<string, object?>? KeyAttributes { get; set; }

    /// <summary>
    /// 非关键属性值(含 Size)
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }
}
