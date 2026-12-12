using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// YjjdkResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class YjjdkResult
{
    /// <summary>
    /// 流水号
    /// </summary>
    [JsonPropertyName("流水號")]
    public string? SerialNumber { get; set; }

    /// <summary>
    /// 传出区
    /// </summary>
    [JsonPropertyName("傳出區")]
    public string? OutZone { get; set; }

    /// <summary>
    /// HK 流水号
    /// </summary>
    [JsonPropertyName("流水號HK")]
    public string? SerialNumberHk { get; set; }

    /// <summary>
    /// 拟出货
    /// </summary>
    [JsonPropertyName("擬出貨")]
    public string? PlannedShipment { get; set; }

    /// <summary>
    /// 拟出时段
    /// </summary>
    [JsonPropertyName("擬出時段")]
    public string? PlannedShipmentPeriod { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    [JsonPropertyName("客戶單號")]
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// PD
    /// </summary>
    [JsonPropertyName("pd")]
    public string? Pd { get; set; }

    /// <summary>
    /// 镜种类 R
    /// </summary>
    [JsonPropertyName("鏡種類R")]
    public string? LensTypeR { get; set; }

    /// <summary>
    /// 附加内容 R
    /// </summary>
    [JsonPropertyName("附加內容R")]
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
    [JsonPropertyName("片數R")]
    public double QtyR { get; set; }

    /// <summary>
    /// 镜种类 L
    /// </summary>
    [JsonPropertyName("鏡種類L")]
    public string? LensTypeL { get; set; }

    /// <summary>
    /// 附加内容 L
    /// </summary>
    [JsonPropertyName("附加內容L")]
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
    [JsonPropertyName("片數L")]
    public double QtyL { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    [JsonPropertyName("焗色")]
    public string? Coating { get; set; }

    /// <summary>
    /// 茶色
    /// </summary>
    [JsonPropertyName("茶色")]
    public string? Br { get; set; }

    /// <summary>
    /// 水银
    /// </summary>
    [JsonPropertyName("水銀")]
    public string? Mirror { get; set; }

    /// <summary>
    /// 染色代号
    /// </summary>
    [JsonPropertyName("染色代號")]
    public string? TintingCode { get; set; }

    /// <summary>
    /// 染色名称
    /// </summary>
    [JsonPropertyName("染色名稱")]
    public string? TintingName { get; set; }

    /// <summary>
    /// 是否 UV
    /// </summary>
    [JsonPropertyName("uv")]
    public bool Uv { get; set; }

    /// <summary>
    /// 是否抛光
    /// </summary>
    [JsonPropertyName("拋光")]
    public bool Polish { get; set; }

    /// <summary>
    /// 彩边
    /// </summary>
    [JsonPropertyName("彩邊")]
    public string? Auro { get; set; }

    /// <summary>
    /// 是否加硬
    /// </summary>
    [JsonPropertyName("加硬")]
    public bool Hard { get; set; }

    /// <summary>
    /// 车边代号
    /// </summary>
    [JsonPropertyName("車邊代號")]
    public string? EdgeCode { get; set; }

    /// <summary>
    /// 开坑代号
    /// </summary>
    [JsonPropertyName("開坑代號")]
    public string? SuperCode { get; set; }

    /// <summary>
    /// 批花代号
    /// </summary>
    [JsonPropertyName("批花代號")]
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 输入日期
    /// </summary>
    [JsonPropertyName("輸入日期")]
    public DateTime? InputDate { get; set; }

    /// <summary>
    /// 收货日期
    /// </summary>
    [JsonPropertyName("收貨日期")]
    public DateTime? ReceiveDate { get; set; }

    /// <summary>
    /// 出货日期
    /// </summary>
    [JsonPropertyName("出貨日期")]
    public DateTime? ShipDate { get; set; }

    /// <summary>
    /// 已扣帐
    /// </summary>
    [JsonPropertyName("已扣帳")]
    public bool Posted { get; set; }

    /// <summary>
    /// 取消单
    /// </summary>
    [JsonPropertyName("取消單")]
    public bool Cancelled { get; set; }

    /// <summary>
    /// 中心 R
    /// </summary>
    [JsonPropertyName("中心R")]
    public string? CenterR { get; set; }

    /// <summary>
    /// 中心 L
    /// </summary>
    [JsonPropertyName("中心L")]
    public string? CenterL { get; set; }

    /// <summary>
    /// 刀边 R
    /// </summary>
    [JsonPropertyName("刀邊R")]
    public bool? KnifeR { get; set; }

    /// <summary>
    /// 刀边 L
    /// </summary>
    [JsonPropertyName("刀邊L")]
    public bool? KnifeL { get; set; }

    /// <summary>
    /// 面弯 R
    /// </summary>
    [JsonPropertyName("面灣R")]
    public string? BaseR { get; set; }

    /// <summary>
    /// 面弯 L
    /// </summary>
    [JsonPropertyName("面灣L")]
    public string? BaseL { get; set; }

    /// <summary>
    /// 镜架模式
    /// </summary>
    [JsonPropertyName("鏡架模式")]
    public string? FrameMode { get; set; }

    /// <summary>
    /// 移中心 R
    /// </summary>
    [JsonPropertyName("移中心R")]
    public string? DecenterR { get; set; }

    /// <summary>
    /// 移中心 L
    /// </summary>
    [JsonPropertyName("移中心L")]
    public string? DecenterL { get; set; }

    /// <summary>
    /// 棱镜度 R
    /// </summary>
    [JsonPropertyName("稜鏡度R")]
    public string? PrismR { get; set; }

    /// <summary>
    /// 棱镜度 L
    /// </summary>
    [JsonPropertyName("稜鏡度L")]
    public string? PrismL { get; set; }

    /// <summary>
    /// 车房
    /// </summary>
    [JsonPropertyName("車房")]
    public bool Workshop { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    [JsonPropertyName("客戶名稱")]
    public string? CustomerName { get; set; }

    /// <summary>
    /// 客户代号
    /// </summary>
    [JsonPropertyName("客戶代號")]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 玻璃胶片
    /// </summary>
    [JsonPropertyName("玻璃膠片")]
    public string? GlassFilm { get; set; }

    /// <summary>
    /// 跟单条码
    /// </summary>
    [JsonPropertyName("跟單條碼")]
    public string? TrackingBarcode { get; set; }

    /// <summary>
    /// 特别注明
    /// </summary>
    [JsonPropertyName("特別注明")]
    public string? Remark { get; set; }

    /// <summary>
    /// 已列印
    /// </summary>
    [JsonPropertyName("已列印")]
    public bool Printed { get; set; }

    /// <summary>
    /// 已处理
    /// </summary>
    [JsonPropertyName("已處理")]
    public bool Processed { get; set; }

    /// <summary>
    /// 镜框代号
    /// </summary>
    [JsonPropertyName("FRAME_CODE")]
    public string? FrameCode { get; set; }

    /// <summary>
    /// 镜框数量
    /// </summary>
    [JsonPropertyName("FRAME_QTY")]
    public int? FrameQty { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    [JsonPropertyName("LAST_UPDATE_DATE")]
    public DateTime? LastUpdateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    [JsonPropertyName("LAST_UPDATED_BY_NAME")]
    public string? LastUpdatedByName { get; set; }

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
}
