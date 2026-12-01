using System.Text.Json.Serialization;
using Snow.Application.Dtos;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 装箱单 DTO: 对应 Java 侧 PackingSlipResponse
/// </summary>
public sealed class PackingSlipDto : AuditedEntityDto
{
    /// <summary>
    /// 二维码
    /// </summary>
    public string QrCode { get; set; } = string.Empty;

    /// <summary>
    /// 箱号
    /// </summary>
    public int CartonNo { get; set; }

    /// <summary>
    /// 订单号
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 门店城市代码
    /// </summary>
    public string? StoreCityCode { get; set; }

    /// <summary>
    /// 门店城市名称
    /// </summary>
    public string? StoreCityName { get; set; }

    /// <summary>
    /// 门店地区代码
    /// </summary>
    public string? StoreAreaCode { get; set; }

    /// <summary>
    /// 下单人
    /// </summary>
    public string? Orderer { get; set; }

    /// <summary>
    /// 品牌
    /// </summary>
    public string? Brand { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    public string Coating { get; set; } = string.Empty;

    /// <summary>
    /// UV
    /// </summary>
    public bool Uv { get; set; }

    /// <summary>
    /// Hard
    /// </summary>
    public bool Hard { get; set; }

    /// <summary>
    /// salesLensCodeR
    /// </summary>
    public string SalesLensCodeR { get; set; } = string.Empty;

    /// <summary>
    /// salesLensNameR
    /// </summary>
    public string SalesLensNameR { get; set; } = string.Empty;

    /// <summary>
    /// isRxR
    /// </summary>
    public bool IsRxR { get; set; } = false;

    /// <summary>
    /// diameterR
    /// </summary>
    public int DiameterR { get; set; } = 0;

    /// <summary>
    /// qtyR
    /// </summary>
    public int QtyR { get; set; } = 0;

    /// <summary>
    /// sphr
    /// </summary>
    [JsonPropertyName("sphr")]
    public decimal? SphR { get; set; }

    /// <summary>
    /// cylr
    /// </summary>
    [JsonPropertyName("cylr")]
    public decimal? CylR { get; set; }

    /// <summary>
    /// axisR
    /// </summary>
    public int AxisR { get; set; } = 0;

    /// <summary>
    /// addR
    /// </summary>
    public decimal? AddR { get; set; }

    /// <summary>
    /// prism1R
    /// </summary>
    public string Prism1R { get; set; } = string.Empty;

    /// <summary>
    /// base1R
    /// </summary>
    public string Base1R { get; set; } = string.Empty;

    /// <summary>
    /// prism2R
    /// </summary>
    public string Prism2R { get; set; } = string.Empty;

    /// <summary>
    /// base2R
    /// </summary>
    public string Base2R { get; set; } = string.Empty;

    /// <summary>
    /// etr
    /// </summary>
    [JsonPropertyName("etr")]
    public string EtR { get; set; } = string.Empty;

    /// <summary>
    /// bcr
    /// </summary>
    [JsonPropertyName("bcr")]
    public string BcR { get; set; } = string.Empty;

    /// <summary>
    /// decenterR
    /// </summary>
    public string DecenterR { get; set; } = string.Empty;

    /// <summary>
    /// angleR
    /// </summary>
    public string AngleR { get; set; } = string.Empty;

    /// <summary>
    /// distanceR
    /// </summary>
    public string DistanceR { get; set; } = string.Empty;

    /// <summary>
    /// thicknessR
    /// </summary>
    public string ThicknessR { get; set; } = string.Empty;

    /// <summary>
    /// colourR
    /// </summary>
    public string ColourR { get; set; } = string.Empty;

    /// <summary>
    /// intermediateDistanceR
    /// </summary>
    public string IntermediateDistanceR { get; set; } = string.Empty;

    /// <summary>
    /// readingDistanceR
    /// </summary>
    public string ReadingDistanceR { get; set; } = string.Empty;

    /// <summary>
    /// vertexDistanceR
    /// </summary>
    public string VertexDistanceR { get; set; } = string.Empty;

    /// <summary>
    /// wrapAngleR
    /// </summary>
    public string WrapAngleR { get; set; } = string.Empty;

    /// <summary>
    /// tiltAngleR
    /// </summary>
    public string TiltAngleR { get; set; } = string.Empty;

    /// <summary>
    /// pdr
    /// </summary>
    [JsonPropertyName("pdr")]
    public decimal? PdR { get; set; }

    /// <summary>
    /// eyePointR
    /// </summary>
    public string EyePointR { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxAR
    /// </summary>
    public string FreamDataBoxAR { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxBR
    /// </summary>
    public string FreamDataBoxBR { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxEDR
    /// </summary>
    public string FreamDataBoxEDR { get; set; } = string.Empty;

    /// <summary>
    /// dblr
    /// </summary>
    [JsonPropertyName("dblr")]
    public decimal? DblR { get; set; }

    /// <summary>
    /// mirrorCoatingR
    /// </summary>
    public string MirrorCoatingR { get; set; } = string.Empty;

    /// <summary>
    /// salesLensCodeL
    /// </summary>
    public string SalesLensCodeL { get; set; } = string.Empty;

    /// <summary>
    /// salesLensNameL
    /// </summary>
    public string SalesLensNameL { get; set; } = string.Empty;

    /// <summary>
    /// isRxL
    /// </summary>
    public bool IsRxL { get; set; } = false;

    /// <summary>
    /// diameterL
    /// </summary>
    public int DiameterL { get; set; } = 0;

    /// <summary>
    /// qtyL
    /// </summary>
    public int QtyL { get; set; } = 0;

    /// <summary>
    /// sphl
    /// </summary>
    [JsonPropertyName("sphl")]
    public decimal? SphL { get; set; }

    /// <summary>
    /// cyll
    /// </summary>
    [JsonPropertyName("cyll")]
    public decimal? CylL { get; set; }

    /// <summary>
    /// axisL
    /// </summary>
    public int AxisL { get; set; } = 0;

    /// <summary>
    /// addL
    /// </summary>
    public decimal? AddL { get; set; }

    /// <summary>
    /// prism1L
    /// </summary>
    public string Prism1L { get; set; } = string.Empty;

    /// <summary>
    /// base1L
    /// </summary>
    public string Base1L { get; set; } = string.Empty;

    /// <summary>
    /// prism2L
    /// </summary>
    public string Prism2L { get; set; } = string.Empty;

    /// <summary>
    /// base2L
    /// </summary>
    public string Base2L { get; set; } = string.Empty;

    /// <summary>
    /// etl
    /// </summary>
    [JsonPropertyName("etl")]
    public string EtL { get; set; } = string.Empty;

    /// <summary>
    /// bcl
    /// </summary>
    [JsonPropertyName("bcl")]
    public string BcL { get; set; } = string.Empty;

    /// <summary>
    /// decenterL
    /// </summary>
    public string DecenterL { get; set; } = string.Empty;

    /// <summary>
    /// angleL
    /// </summary>
    public string AngleL { get; set; } = string.Empty;

    /// <summary>
    /// distanceL
    /// </summary>
    public string DistanceL { get; set; } = string.Empty;

    /// <summary>
    /// thicknessL
    /// </summary>
    public string ThicknessL { get; set; } = string.Empty;

    /// <summary>
    /// colourL
    /// </summary>
    public string ColourL { get; set; } = string.Empty;

    /// <summary>
    /// intermediateDistanceL
    /// </summary>
    public string IntermediateDistanceL { get; set; } = string.Empty;

    /// <summary>
    /// readingDistanceL
    /// </summary>
    public string ReadingDistanceL { get; set; } = string.Empty;

    /// <summary>
    /// vertexDistanceL
    /// </summary>
    public string VertexDistanceL { get; set; } = string.Empty;

    /// <summary>
    /// wrapAngleL
    /// </summary>
    public string WrapAngleL { get; set; } = string.Empty;

    /// <summary>
    /// tiltAngleL
    /// </summary>
    public string TiltAngleL { get; set; } = string.Empty;

    /// <summary>
    /// pdl
    /// </summary>
    [JsonPropertyName("pdl")]
    public decimal? PdL { get; set; }

    /// <summary>
    /// eyePointL
    /// </summary>
    public string EyePointL { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxAL
    /// </summary>
    public string FreamDataBoxAL { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxBL
    /// </summary>
    public string FreamDataBoxBL { get; set; } = string.Empty;

    /// <summary>
    /// freamDataBoxEDL
    /// </summary>
    public string FreamDataBoxEDL { get; set; } = string.Empty;

    /// <summary>
    /// dbll
    /// </summary>
    [JsonPropertyName("dbll")]
    public decimal? DblL { get; set; }

    /// <summary>
    /// mirrorCoatingL
    /// </summary>
    public string MirrorCoatingL { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 出货时间
    /// </summary>
    public DateTime DeliveredOn { get; set; }
}
