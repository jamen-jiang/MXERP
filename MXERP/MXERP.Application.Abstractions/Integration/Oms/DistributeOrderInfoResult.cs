using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Oms;

/// <summary>
/// DistributeOrderInfoResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class DistributeOrderInfoResult
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

    /// <summary>
    /// 文件名
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// 流水号
    /// </summary>
    [JsonPropertyName("sequenceNum")]
    public string? SequenceNum { get; set; }

    /// <summary>
    /// 订单号
    /// </summary>
    [JsonPropertyName("orderNo")]
    public string? OrderNo { get; set; }

    /// <summary>
    /// 出货品
    /// </summary>
    [JsonPropertyName("outGood")]
    public string? OutGood { get; set; }

    /// <summary>
    /// 出货时间
    /// </summary>
    [JsonPropertyName("outGoodTime")]
    public string? OutGoodTime { get; set; }

    /// <summary>
    /// 右眼镜片尺寸
    /// </summary>
    [JsonPropertyName("rLensSize")]
    public int? RLensSize { get; set; }

    /// <summary>
    /// 右眼镜片类型
    /// </summary>
    [JsonPropertyName("rLensType")]
    public string? RLensType { get; set; }

    /// <summary>
    /// 右眼球镜
    /// </summary>
    [JsonPropertyName("rSph")]
    public int? RSph { get; set; }

    /// <summary>
    /// 右眼柱镜
    /// </summary>
    [JsonPropertyName("rCyl")]
    public int? RCyl { get; set; }

    /// <summary>
    /// 右眼轴位
    /// </summary>
    [JsonPropertyName("rAxis")]
    public int? RAxis { get; set; }

    /// <summary>
    /// 右眼下加光
    /// </summary>
    [JsonPropertyName("rAdds")]
    public int? RAdds { get; set; }

    /// <summary>
    /// 右眼片数
    /// </summary>
    [JsonPropertyName("rQty")]
    public int? RQty { get; set; }

    /// <summary>
    /// 左眼镜片尺寸
    /// </summary>
    [JsonPropertyName("lLensSize")]
    public int? LLensSize { get; set; }

    /// <summary>
    /// 左眼镜片类型
    /// </summary>
    [JsonPropertyName("lLensType")]
    public string? LLensType { get; set; }

    /// <summary>
    /// 左眼球镜
    /// </summary>
    [JsonPropertyName("lSph")]
    public int? LSph { get; set; }

    /// <summary>
    /// 左眼柱镜
    /// </summary>
    [JsonPropertyName("lCyl")]
    public int? LCyl { get; set; }

    /// <summary>
    /// 左眼轴位
    /// </summary>
    [JsonPropertyName("lAxis")]
    public int? LAxis { get; set; }

    /// <summary>
    /// 左眼下加光
    /// </summary>
    [JsonPropertyName("lAdds")]
    public int? LAdds { get; set; }

    /// <summary>
    /// 左眼片数
    /// </summary>
    [JsonPropertyName("lQty")]
    public int? LQty { get; set; }

    /// <summary>
    /// 染色代号
    /// </summary>
    [JsonPropertyName("tintCode")]
    public string? TintCode { get; set; }

    /// <summary>
    /// 染色内容
    /// </summary>
    [JsonPropertyName("tintContent")]
    public string? TintContent { get; set; }

    /// <summary>
    /// 是否 UV
    /// </summary>
    [JsonPropertyName("uv")]
    public bool? Uv { get; set; }

    /// <summary>
    /// 是否加硬
    /// </summary>
    [JsonPropertyName("hard")]
    public bool? Hard { get; set; }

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
    [JsonPropertyName("mir")]
    public string? Mir { get; set; }

    /// <summary>
    /// 右眼中心
    /// </summary>
    [JsonPropertyName("rCp")]
    public string? RCp { get; set; }

    /// <summary>
    /// 左眼中心
    /// </summary>
    [JsonPropertyName("lCp")]
    public string? LCp { get; set; }

    /// <summary>
    /// 右眼基弧
    /// </summary>
    [JsonPropertyName("rBase")]
    public string? RBase { get; set; }

    /// <summary>
    /// 左眼基弧
    /// </summary>
    [JsonPropertyName("lBase")]
    public string? LBase { get; set; }

    /// <summary>
    /// 右眼刀边
    /// </summary>
    [JsonPropertyName("rKnifeSider")]
    public bool? RKnifeSider { get; set; }

    /// <summary>
    /// 左眼刀边
    /// </summary>
    [JsonPropertyName("lKnifeSider")]
    public bool? LKnifeSider { get; set; }

    /// <summary>
    /// 右眼移中心
    /// </summary>
    [JsonPropertyName("rDecenter")]
    public string? RDecenter { get; set; }

    /// <summary>
    /// 左眼移中心
    /// </summary>
    [JsonPropertyName("lDecenter")]
    public string? LDecenter { get; set; }

    /// <summary>
    /// 右眼棱镜
    /// </summary>
    [JsonPropertyName("rPrism")]
    public string? RPrism { get; set; }

    /// <summary>
    /// 左眼棱镜
    /// </summary>
    [JsonPropertyName("lPrism")]
    public string? LPrism { get; set; }

    /// <summary>
    /// 输入日期
    /// </summary>
    [JsonPropertyName("inputDate")]
    public DateTime? InputDate { get; set; }

    /// <summary>
    /// 输出日期
    /// </summary>
    [JsonPropertyName("outputDate")]
    public DateTime? OutputDate { get; set; }

    /// <summary>
    /// 是否已列印
    /// </summary>
    [JsonPropertyName("printed")]
    public bool? Printed { get; set; }

    /// <summary>
    /// 是否列印包装
    /// </summary>
    [JsonPropertyName("printBag")]
    public bool? PrintBag { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [JsonPropertyName("remark")]
    public string? Remark { get; set; }

    /// <summary>
    /// 镜片材质
    /// </summary>
    [JsonPropertyName("lensMaterial")]
    public string? LensMaterial { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    /// <summary>
    /// PD
    /// </summary>
    [JsonPropertyName("pd")]
    public string? Pd { get; set; }

    /// <summary>
    /// 是否抛光
    /// </summary>
    [JsonPropertyName("polish")]
    public bool? Polish { get; set; }

    /// <summary>
    /// 彩边
    /// </summary>
    [JsonPropertyName("auro")]
    public string? Auro { get; set; }

    /// <summary>
    /// 车边
    /// </summary>
    [JsonPropertyName("edge")]
    public string? Edge { get; set; }

    /// <summary>
    /// 开坑
    /// </summary>
    [JsonPropertyName("sup")]
    public string? Sup { get; set; }

    /// <summary>
    /// 批花
    /// </summary>
    [JsonPropertyName("special")]
    public string? Special { get; set; }

    /// <summary>
    /// 批花代号
    /// </summary>
    [JsonPropertyName("specialCode")]
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 镜架代号
    /// </summary>
    [JsonPropertyName("frameCode")]
    public string? FrameCode { get; set; }

    /// <summary>
    /// 供应商
    /// </summary>
    [JsonPropertyName("supplier")]
    public string? Supplier { get; set; }

    /// <summary>
    /// 车边标志
    /// </summary>
    [JsonPropertyName("cutFlag")]
    public bool? CutFlag { get; set; }

    /// <summary>
    /// 库存标志
    /// </summary>
    [JsonPropertyName("stockFlag")]
    public bool? StockFlag { get; set; }

    /// <summary>
    /// 订单类型
    /// </summary>
    [JsonPropertyName("orderType")]
    public string? OrderType { get; set; }

    /// <summary>
    /// 指定区域代号
    /// </summary>
    [JsonPropertyName("designatedZoneCode")]
    public string? DesignatedZoneCode { get; set; }

    /// <summary>
    /// 创建电脑
    /// </summary>
    [JsonPropertyName("createByComputer")]
    public string? CreateByComputer { get; set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    [JsonPropertyName("successed")]
    public bool IsSuccessed { get; set; }

    /// <summary>
    /// 失败消息
    /// </summary>
    [JsonPropertyName("failedMessage")]
    public string? FailedMessage { get; set; }

    /// <summary>
    /// 索引
    /// </summary>
    [JsonPropertyName("index")]
    public string? Index { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    [JsonPropertyName("creationDate")]
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// 是否已发送
    /// </summary>
    [JsonPropertyName("sended")]
    public bool? Sended { get; set; }

    /// <summary>
    /// 是否已拒绝
    /// </summary>
    [JsonPropertyName("rejected")]
    public bool? Rejected { get; set; }

    /// <summary>
    /// 右眼 HKO Unicode
    /// </summary>
    [JsonPropertyName("rhkoUnicode")]
    public string? RhkoUnicode { get; set; }

    /// <summary>
    /// 右眼品牌代号
    /// </summary>
    [JsonPropertyName("rbrandCode")]
    public string? RbrandCode { get; set; }

    /// <summary>
    /// 右眼品牌描述
    /// </summary>
    [JsonPropertyName("rbrandDesc")]
    public string? RbrandDesc { get; set; }

    /// <summary>
    /// 左眼 HKO Unicode
    /// </summary>
    [JsonPropertyName("lhkoUnicode")]
    public string? LhkoUnicode { get; set; }

    /// <summary>
    /// 左眼品牌代号
    /// </summary>
    [JsonPropertyName("lbrandCode")]
    public string? LbrandCode { get; set; }

    /// <summary>
    /// 左眼品牌描述
    /// </summary>
    [JsonPropertyName("lbrandDesc")]
    public string? LbrandDesc { get; set; }
}
