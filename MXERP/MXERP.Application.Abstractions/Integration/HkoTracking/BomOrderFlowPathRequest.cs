using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.HkoTracking;

/// <summary>
/// BomOrderFlowPathRequest（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BomOrderFlowPathRequest
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

    /// <summary>
    /// 零售订单主键
    /// </summary>
    [JsonPropertyName("retailOrderId")]
    public long RetailOrderId { get; set; }

    /// <summary>
    /// 完整流水号
    /// </summary>
    [JsonPropertyName("fullSequenceNumber")]
    public string? FullSequenceNumber { get; set; }

    /// <summary>
    /// 组织
    /// </summary>
    [JsonPropertyName("organization")]
    public string? Organization { get; set; }

    /// <summary>
    /// 区域
    /// </summary>
    [JsonPropertyName("zone")]
    public string? Zone { get; set; }

    /// <summary>
    /// 工序代号
    /// </summary>
    [JsonPropertyName("processCode")]
    public string? ProcessCode { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    [JsonPropertyName("processName")]
    public string? ProcessName { get; set; }

    /// <summary>
    /// 工序内容
    /// </summary>
    [JsonPropertyName("processContent")]
    public string? ProcessContent { get; set; }

    /// <summary>
    /// 流水号
    /// </summary>
    [JsonPropertyName("sequenceNumber")]
    public string? SequenceNumber { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barCode")]
    public string? BarCode { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    [JsonPropertyName("lastUpdateDate")]
    public DateTime? LastUpdateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    [JsonPropertyName("lastUpdateBy")]
    public string? LastUpdateBy { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    [JsonPropertyName("creationDate")]
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>
    /// 电脑名
    /// </summary>
    [JsonPropertyName("computerName")]
    public string? ComputerName { get; set; }

    /// <summary>
    /// 属性 1
    /// </summary>
    [JsonPropertyName("attribute1")]
    public string? Attribute1 { get; set; }

    /// <summary>
    /// 属性 2
    /// </summary>
    [JsonPropertyName("attribute2")]
    public string? Attribute2 { get; set; }

    /// <summary>
    /// 属性 3
    /// </summary>
    [JsonPropertyName("attribute3")]
    public string? Attribute3 { get; set; }

    /// <summary>
    /// 属性 4
    /// </summary>
    [JsonPropertyName("attribute4")]
    public string? Attribute4 { get; set; }

    /// <summary>
    /// 属性 5
    /// </summary>
    [JsonPropertyName("attribute5")]
    public string? Attribute5 { get; set; }

    /// <summary>
    /// 属性 6
    /// </summary>
    [JsonPropertyName("attribute6")]
    public string? Attribute6 { get; set; }

    /// <summary>
    /// 属性 7
    /// </summary>
    [JsonPropertyName("attribute7")]
    public string? Attribute7 { get; set; }

    /// <summary>
    /// 属性 8
    /// </summary>
    [JsonPropertyName("attribute8")]
    public string? Attribute8 { get; set; }

    /// <summary>
    /// 属性 9
    /// </summary>
    [JsonPropertyName("attribute9")]
    public string? Attribute9 { get; set; }

    /// <summary>
    /// 属性 10
    /// </summary>
    [JsonPropertyName("attribute10")]
    public string? Attribute10 { get; set; }
}
