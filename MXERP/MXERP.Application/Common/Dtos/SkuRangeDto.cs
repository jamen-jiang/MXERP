using System.Text.Json.Serialization;

namespace MXERP.Application.Common.Dtos;

/// <summary>
/// Sku 度数区间载体: 同时供 GetSkus API 和 Excel 内部流程使用
/// </summary>
/// <remarks>
/// 成品度数矩阵导出要先知道某个产品有哪些 SPH/CYL 组合(取 Sku.SpecAttributes),
/// 对外仅序列化三个 Id 和 SpecAttributes; 其余内部字段通过 JsonIgnore 隐藏。
/// </remarks>
public sealed class SkuRangeDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    [JsonIgnore]
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [JsonIgnore]
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    [JsonIgnore]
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
    [JsonIgnore]
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    [JsonIgnore]
    public string? SpuName { get; set; }

    /// <summary>
    /// 关键属性值(含 SPH/CYL)
    /// </summary>
    public SpecAttributesDto? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性值(含 Size)
    /// </summary>
    [JsonIgnore]
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 产品属性值
    /// </summary>
    [JsonIgnore]
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }
}
