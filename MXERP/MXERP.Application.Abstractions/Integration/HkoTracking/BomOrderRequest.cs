using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.HkoTracking;

/// <summary>
/// BomOrderRequest（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BomOrderRequest
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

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
    /// 流水号
    /// </summary>
    [JsonPropertyName("sequenceNumber")]
    public string? SequenceNumber { get; set; }

    /// <summary>
    /// 来源区域
    /// </summary>
    [JsonPropertyName("fromZone")]
    public string? FromZone { get; set; }

    /// <summary>
    /// HK 流水号
    /// </summary>
    [JsonPropertyName("hkSequenceNumber")]
    public string? HkSequenceNumber { get; set; }

    /// <summary>
    /// 拟出货日期
    /// </summary>
    [JsonPropertyName("deliveryDate")]
    public string? DeliveryDate { get; set; }

    /// <summary>
    /// 出货时段
    /// </summary>
    [JsonPropertyName("timeOut")]
    public string? TimeOut { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    [JsonPropertyName("orderNumber")]
    public string? OrderNumber { get; set; }

    /// <summary>
    /// PD（瞳距）
    /// </summary>
    [JsonPropertyName("pd")]
    public string? Pd { get; set; }

    /// <summary>
    /// 镜种类 R
    /// </summary>
    [JsonPropertyName("lensR")]
    public string? LensR { get; set; }

    /// <summary>
    /// 附加说明 R
    /// </summary>
    [JsonPropertyName("descR")]
    public string? DescR { get; set; }

    /// <summary>
    /// 球镜 R
    /// </summary>
    [JsonPropertyName("sphr")]
    public int Sphr { get; set; }

    /// <summary>
    /// 柱镜 R
    /// </summary>
    [JsonPropertyName("cylr")]
    public int Cylr { get; set; }

    /// <summary>
    /// 轴位 R
    /// </summary>
    [JsonPropertyName("axisr")]
    public int Axisr { get; set; }

    /// <summary>
    /// 下加光 R
    /// </summary>
    [JsonPropertyName("addr")]
    public int Addr { get; set; }

    /// <summary>
    /// 片数 R
    /// </summary>
    [JsonPropertyName("qtyR")]
    public int QtyR { get; set; }

    /// <summary>
    /// 镜种类 L
    /// </summary>
    [JsonPropertyName("lensL")]
    public string? LensL { get; set; }

    /// <summary>
    /// 附加说明 L
    /// </summary>
    [JsonPropertyName("descL")]
    public string? DescL { get; set; }

    /// <summary>
    /// 球镜 L
    /// </summary>
    [JsonPropertyName("sphl")]
    public int Sphl { get; set; }

    /// <summary>
    /// 柱镜 L
    /// </summary>
    [JsonPropertyName("cyll")]
    public int Cyll { get; set; }

    /// <summary>
    /// 轴位 L
    /// </summary>
    [JsonPropertyName("axisl")]
    public int Axisl { get; set; }

    /// <summary>
    /// 下加光 L
    /// </summary>
    [JsonPropertyName("addl")]
    public int Addl { get; set; }

    /// <summary>
    /// 片数 L
    /// </summary>
    [JsonPropertyName("qtyL")]
    public int QtyL { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    [JsonPropertyName("coating")]
    public string? Coating { get; set; }

    /// <summary>
    /// 茶色
    /// </summary>
    [JsonPropertyName("br")]
    public string? Br { get; set; }

    /// <summary>
    /// 水银
    /// </summary>
    [JsonPropertyName("mirror")]
    public string? Mirror { get; set; }

    /// <summary>
    /// 染色代号
    /// </summary>
    [JsonPropertyName("tintingCode")]
    public string? TintingCode { get; set; }

    /// <summary>
    /// 染色名称
    /// </summary>
    [JsonPropertyName("tintingName")]
    public string? TintingName { get; set; }

    /// <summary>
    /// 是否 UV
    /// </summary>
    [JsonPropertyName("uv")]
    public bool Uv { get; set; }

    /// <summary>
    /// 是否加硬
    /// </summary>
    [JsonPropertyName("hard")]
    public bool Hard { get; set; }

    /// <summary>
    /// 是否抛光
    /// </summary>
    [JsonPropertyName("polish")]
    public bool Polish { get; set; }

    /// <summary>
    /// 彩边
    /// </summary>
    [JsonPropertyName("auro")]
    public string? Auro { get; set; }

    /// <summary>
    /// 车边代号
    /// </summary>
    [JsonPropertyName("edgeCode")]
    public string? EdgeCode { get; set; }

    /// <summary>
    /// 开坑代号
    /// </summary>
    [JsonPropertyName("superCode")]
    public string? SuperCode { get; set; }

    /// <summary>
    /// 批花代号
    /// </summary>
    [JsonPropertyName("specialCode")]
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 订单日期
    /// </summary>
    [JsonPropertyName("orderDate")]
    public DateTime? OrderDate { get; set; }

    /// <summary>
    /// 收货日期
    /// </summary>
    [JsonPropertyName("putDate")]
    public DateTime? PutDate { get; set; }

    /// <summary>
    /// 出厂日期
    /// </summary>
    [JsonPropertyName("orderDispatch")]
    public DateTime? OrderDispatch { get; set; }

    /// <summary>
    /// 是否已收货
    /// </summary>
    [JsonPropertyName("putGood")]
    public bool PutGood { get; set; }

    /// <summary>
    /// 是否取消
    /// </summary>
    [JsonPropertyName("cancelled")]
    public bool Cancelled { get; set; }

    /// <summary>
    /// 中心 R
    /// </summary>
    [JsonPropertyName("cpr")]
    public string? Cpr { get; set; }

    /// <summary>
    /// 中心 L
    /// </summary>
    [JsonPropertyName("cpl")]
    public string? Cpl { get; set; }

    /// <summary>
    /// 车边 R
    /// </summary>
    [JsonPropertyName("cutr")]
    public bool? Cutr { get; set; }

    /// <summary>
    /// 车边 L
    /// </summary>
    [JsonPropertyName("cutl")]
    public bool? Cutl { get; set; }

    /// <summary>
    /// 面弯 R
    /// </summary>
    [JsonPropertyName("baseR")]
    public string? BaseR { get; set; }

    /// <summary>
    /// 面弯 L
    /// </summary>
    [JsonPropertyName("baseL")]
    public string? BaseL { get; set; }

    /// <summary>
    /// 镜架模式
    /// </summary>
    [JsonPropertyName("frameMode")]
    public string? FrameMode { get; set; }

    /// <summary>
    /// 移中心 R
    /// </summary>
    [JsonPropertyName("decenterR")]
    public string? DecenterR { get; set; }

    /// <summary>
    /// 移中心 L
    /// </summary>
    [JsonPropertyName("decenterL")]
    public string? DecenterL { get; set; }

    /// <summary>
    /// 棱镜度 R
    /// </summary>
    [JsonPropertyName("prismR")]
    public string? PrismR { get; set; }

    /// <summary>
    /// 棱镜度 L
    /// </summary>
    [JsonPropertyName("prismL")]
    public string? PrismL { get; set; }

    /// <summary>
    /// 是否 RX
    /// </summary>
    [JsonPropertyName("rx")]
    public bool IsRx { get; set; }

    /// <summary>
    /// 客户代号
    /// </summary>
    [JsonPropertyName("customerCode")]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    [JsonPropertyName("customerName")]
    public string? CustomerName { get; set; }

    /// <summary>
    /// 材质
    /// </summary>
    [JsonPropertyName("gorp")]
    public string? Gorp { get; set; }

    /// <summary>
    /// 跟单条码
    /// </summary>
    [JsonPropertyName("barCode")]
    public string? BarCode { get; set; }

    /// <summary>
    /// 特别注明
    /// </summary>
    [JsonPropertyName("remark")]
    public string? Remark { get; set; }

    /// <summary>
    /// 是否已列印
    /// </summary>
    [JsonPropertyName("printed")]
    public bool Printed { get; set; }

    /// <summary>
    /// 是否已处理
    /// </summary>
    [JsonPropertyName("processed")]
    public bool Processed { get; set; }

    /// <summary>
    /// 参考单号
    /// </summary>
    [JsonPropertyName("refOrderNumber")]
    public string? RefOrderNumber { get; set; }
}
