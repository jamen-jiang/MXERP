using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Jpdb;

/// <summary>
/// As501OrderResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class As501OrderResult
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    /// <summary>
    /// 品牌
    /// </summary>
    [JsonPropertyName("brand")]
    public string? Brand { get; set; }

    /// <summary>
    /// 订单号
    /// </summary>
    [JsonPropertyName("orderNumber")]
    public string? OrderNumber { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    [JsonPropertyName("coating")]
    public string? Coating { get; set; }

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
    /// 导入日期
    /// </summary>
    [JsonPropertyName("importDate")]
    public DateTime? ImportDate { get; set; }

    /// <summary>
    /// 是否出口
    /// </summary>
    [JsonPropertyName("export")]
    public bool? Export { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [JsonPropertyName("remark")]
    public string? Remark { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    /// <summary>
    /// 右眼镜片代号
    /// </summary>
    [JsonPropertyName("rLensCode")]
    public string? RLensCode { get; set; }

    /// <summary>
    /// 右眼镜片名称
    /// </summary>
    [JsonPropertyName("rLensName")]
    public string? RLensName { get; set; }

    /// <summary>
    /// 右眼是否 RX
    /// </summary>
    [JsonPropertyName("rIsRx")]
    public bool? RIsRx { get; set; }

    /// <summary>
    /// 右眼直径
    /// </summary>
    [JsonPropertyName("rDiameter")]
    public double? RDiameter { get; set; }

    /// <summary>
    /// 右眼片数
    /// </summary>
    [JsonPropertyName("rQty")]
    public int? RQty { get; set; }

    /// <summary>
    /// 右眼球镜
    /// </summary>
    [JsonPropertyName("rSph")]
    public decimal? RSph { get; set; }

    /// <summary>
    /// 右眼柱镜
    /// </summary>
    [JsonPropertyName("rCyl")]
    public decimal? RCyl { get; set; }

    /// <summary>
    /// 右眼轴位
    /// </summary>
    [JsonPropertyName("rAxis")]
    public int? RAxis { get; set; }

    /// <summary>
    /// 右眼下加光
    /// </summary>
    [JsonPropertyName("rAdd")]
    public decimal? RAdd { get; set; }

    /// <summary>
    /// 右眼棱镜 1
    /// </summary>
    [JsonPropertyName("rPrism1")]
    public string? RPrism1 { get; set; }

    /// <summary>
    /// 右眼基弧 1
    /// </summary>
    [JsonPropertyName("rBase1")]
    public string? RBase1 { get; set; }

    /// <summary>
    /// 右眼棱镜 2
    /// </summary>
    [JsonPropertyName("rPrism2")]
    public string? RPrism2 { get; set; }

    /// <summary>
    /// 右眼基弧 2
    /// </summary>
    [JsonPropertyName("rBase2")]
    public string? RBase2 { get; set; }

    /// <summary>
    /// 右眼 ET
    /// </summary>
    [JsonPropertyName("rEt")]
    public string? REt { get; set; }

    /// <summary>
    /// 右眼 BC
    /// </summary>
    [JsonPropertyName("rBc")]
    public string? RBc { get; set; }

    /// <summary>
    /// 右眼移中心
    /// </summary>
    [JsonPropertyName("rDecenter")]
    public string? RDecenter { get; set; }

    /// <summary>
    /// 右眼角度
    /// </summary>
    [JsonPropertyName("rAngle")]
    public string? RAngle { get; set; }

    /// <summary>
    /// 右眼距离
    /// </summary>
    [JsonPropertyName("rDistance")]
    public string? RDistance { get; set; }

    /// <summary>
    /// 右眼厚度
    /// </summary>
    [JsonPropertyName("rThickness")]
    public string? RThickness { get; set; }

    /// <summary>
    /// 右眼颜色
    /// </summary>
    [JsonPropertyName("rColour")]
    public string? RColour { get; set; }

    /// <summary>
    /// 右眼中距
    /// </summary>
    [JsonPropertyName("rIintermediateDistance")]
    public string? RIintermediateDistance { get; set; }

    /// <summary>
    /// 右眼阅读距离
    /// </summary>
    [JsonPropertyName("rRreadingDistance")]
    public string? RRreadingDistance { get; set; }

    /// <summary>
    /// 右眼镜顶距
    /// </summary>
    [JsonPropertyName("rVvertexDistance")]
    public string? RVvertexDistance { get; set; }

    /// <summary>
    /// 右眼包裹角
    /// </summary>
    [JsonPropertyName("rWwrapAngle")]
    public string? RWwrapAngle { get; set; }

    /// <summary>
    /// 右眼倾斜角
    /// </summary>
    [JsonPropertyName("rTtiltAngle")]
    public string? RTtiltAngle { get; set; }

    /// <summary>
    /// 右眼瞳距
    /// </summary>
    [JsonPropertyName("rPd")]
    public decimal? RPd { get; set; }

    /// <summary>
    /// 右眼眼点
    /// </summary>
    [JsonPropertyName("rEyePoint")]
    public string? REyePoint { get; set; }

    /// <summary>
    /// 右眼镜框数据 A
    /// </summary>
    [JsonPropertyName("rFreamDataBoxA")]
    public string? RFreamDataBoxA { get; set; }

    /// <summary>
    /// 右眼镜框数据 B
    /// </summary>
    [JsonPropertyName("rFreamDataBoxB")]
    public string? RFreamDataBoxB { get; set; }

    /// <summary>
    /// 右眼镜框数据 ED
    /// </summary>
    [JsonPropertyName("rFreamDataBoxEd")]
    public string? RFreamDataBoxEd { get; set; }

    /// <summary>
    /// 右眼 DBL
    /// </summary>
    [JsonPropertyName("rDbl")]
    public decimal? RDbl { get; set; }

    /// <summary>
    /// 左眼镜片代号
    /// </summary>
    [JsonPropertyName("lLensCode")]
    public string? LLensCode { get; set; }

    /// <summary>
    /// 左眼镜片名称
    /// </summary>
    [JsonPropertyName("lLensName")]
    public string? LLensName { get; set; }

    /// <summary>
    /// 左眼是否 RX
    /// </summary>
    [JsonPropertyName("lIsRx")]
    public bool? LIsRx { get; set; }

    /// <summary>
    /// 左眼直径
    /// </summary>
    [JsonPropertyName("lDiameter")]
    public double? LDiameter { get; set; }

    /// <summary>
    /// 左眼片数
    /// </summary>
    [JsonPropertyName("lQty")]
    public int? LQty { get; set; }

    /// <summary>
    /// 左眼球镜
    /// </summary>
    [JsonPropertyName("lSph")]
    public decimal? LSph { get; set; }

    /// <summary>
    /// 左眼柱镜
    /// </summary>
    [JsonPropertyName("lCyl")]
    public decimal? LCyl { get; set; }

    /// <summary>
    /// 左眼轴位
    /// </summary>
    [JsonPropertyName("lAxis")]
    public int? LAxis { get; set; }

    /// <summary>
    /// 左眼下加光
    /// </summary>
    [JsonPropertyName("lAdd")]
    public decimal? LAdd { get; set; }

    /// <summary>
    /// 左眼棱镜 1
    /// </summary>
    [JsonPropertyName("lPrism1")]
    public string? LPrism1 { get; set; }

    /// <summary>
    /// 左眼基弧 1
    /// </summary>
    [JsonPropertyName("lBase1")]
    public string? LBase1 { get; set; }

    /// <summary>
    /// 左眼棱镜 2
    /// </summary>
    [JsonPropertyName("lPrism2")]
    public string? LPrism2 { get; set; }

    /// <summary>
    /// 左眼基弧 2
    /// </summary>
    [JsonPropertyName("lBase2")]
    public string? LBase2 { get; set; }

    /// <summary>
    /// 左眼 ET
    /// </summary>
    [JsonPropertyName("lEt")]
    public string? LEt { get; set; }

    /// <summary>
    /// 左眼 BC
    /// </summary>
    [JsonPropertyName("lBc")]
    public string? LBc { get; set; }

    /// <summary>
    /// 左眼移中心
    /// </summary>
    [JsonPropertyName("lDecenter")]
    public string? LDecenter { get; set; }

    /// <summary>
    /// 左眼角度
    /// </summary>
    [JsonPropertyName("lAngle")]
    public string? LAngle { get; set; }

    /// <summary>
    /// 左眼距离
    /// </summary>
    [JsonPropertyName("lDistance")]
    public string? LDistance { get; set; }

    /// <summary>
    /// 左眼厚度
    /// </summary>
    [JsonPropertyName("lThickness")]
    public string? LThickness { get; set; }

    /// <summary>
    /// 左眼颜色
    /// </summary>
    [JsonPropertyName("lColour")]
    public string? LColour { get; set; }

    /// <summary>
    /// 左眼中距
    /// </summary>
    [JsonPropertyName("lIintermediateDistance")]
    public string? LIintermediateDistance { get; set; }

    /// <summary>
    /// 左眼阅读距离
    /// </summary>
    [JsonPropertyName("lRreadingDistance")]
    public string? LRreadingDistance { get; set; }

    /// <summary>
    /// 左眼镜顶距
    /// </summary>
    [JsonPropertyName("lVvertexDistance")]
    public string? LVvertexDistance { get; set; }

    /// <summary>
    /// 左眼包裹角
    /// </summary>
    [JsonPropertyName("lWwrapAngle")]
    public string? LWwrapAngle { get; set; }

    /// <summary>
    /// 左眼倾斜角
    /// </summary>
    [JsonPropertyName("lTtiltAngle")]
    public string? LTtiltAngle { get; set; }

    /// <summary>
    /// 左眼瞳距
    /// </summary>
    [JsonPropertyName("lPd")]
    public decimal? LPd { get; set; }

    /// <summary>
    /// 左眼眼点
    /// </summary>
    [JsonPropertyName("lEyePoint")]
    public string? LEyePoint { get; set; }

    /// <summary>
    /// 左眼镜框数据 A
    /// </summary>
    [JsonPropertyName("lFreamDataBoxA")]
    public string? LFreamDataBoxA { get; set; }

    /// <summary>
    /// 左眼镜框数据 B
    /// </summary>
    [JsonPropertyName("lFreamDataBoxB")]
    public string? LFreamDataBoxB { get; set; }

    /// <summary>
    /// 左眼镜框数据 ED
    /// </summary>
    [JsonPropertyName("lFreamDataBoxEd")]
    public string? LFreamDataBoxEd { get; set; }

    /// <summary>
    /// 左眼 DBL
    /// </summary>
    [JsonPropertyName("lDbl")]
    public decimal? LDbl { get; set; }

    /// <summary>
    /// 右眼水银镀膜
    /// </summary>
    [JsonPropertyName("rMirrorCoating")]
    public string? RMirrorCoating { get; set; }

    /// <summary>
    /// 左眼水银镀膜
    /// </summary>
    [JsonPropertyName("lMirrorCoating")]
    public string? LMirrorCoating { get; set; }

    /// <summary>
    /// 右眼 CTO
    /// </summary>
    [JsonPropertyName("rCto")]
    public int? RCto { get; set; }

    /// <summary>
    /// 左眼 CTO
    /// </summary>
    [JsonPropertyName("lCto")]
    public int? LCto { get; set; }

    /// <summary>
    /// 右眼内移
    /// </summary>
    [JsonPropertyName("rInset")]
    public int? RInset { get; set; }

    /// <summary>
    /// 左眼内移
    /// </summary>
    [JsonPropertyName("lInset")]
    public int? LInset { get; set; }

    /// <summary>
    /// 右眼镜圈类型
    /// </summary>
    [JsonPropertyName("rRimType")]
    public int? RRimType { get; set; }

    /// <summary>
    /// 左眼镜圈类型
    /// </summary>
    [JsonPropertyName("lRimType")]
    public int? LRimType { get; set; }

    /// <summary>
    /// 右眼尖边
    /// </summary>
    [JsonPropertyName("rSharp")]
    public int? RSharp { get; set; }

    /// <summary>
    /// 左眼尖边
    /// </summary>
    [JsonPropertyName("lSharp")]
    public int? LSharp { get; set; }

    /// <summary>
    /// 右眼 CT
    /// </summary>
    [JsonPropertyName("rCt")]
    public string? RCt { get; set; }

    /// <summary>
    /// 左眼 CT
    /// </summary>
    [JsonPropertyName("lCt")]
    public string? LCt { get; set; }

    /// <summary>
    /// 门店号
    /// </summary>
    [JsonPropertyName("storeNo")]
    public string? StoreNo { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    [JsonPropertyName("customerName")]
    public string? CustomerName { get; set; }
}
