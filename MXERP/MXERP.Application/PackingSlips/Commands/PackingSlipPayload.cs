using System.Text.Json.Serialization;
using MXERP.Domain.PackingSlips;

namespace MXERP.Application.PackingSlips.Commands;

/// <summary>
/// 装箱单数据载荷(对应 Java 侧 74 字段的 AddPackingSlipCommand / ImportPackingSlipCommand)
/// </summary>
/// <remarks>
/// Java 侧 Add/Import 是两条几乎同形的命令, 字段完全一致, 只在 uv/hard/isRxR/isRxL 的默认值处理上不同
/// (Add 用 Objects.requireNonNullElse(x, false), Import 直接赋值)。.NET 侧布尔字段本身就是值类型,
/// 缺省即 false, 因此两条命令共用一个载荷类型。
/// </remarks>
public sealed class PackingSlipPayload
{
    /// <summary>
    /// orderNumber
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// customerOrderNumber
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// storeCode
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// orderer
    /// </summary>
    public string? Orderer { get; set; }

    /// <summary>
    /// brand
    /// </summary>
    public string? Brand { get; set; }

    /// <summary>
    /// coating
    /// </summary>
    public string Coating { get; set; } = string.Empty;

    /// <summary>
    /// uv
    /// </summary>
    public bool Uv { get; set; } = false;

    /// <summary>
    /// hard
    /// </summary>
    public bool Hard { get; set; } = false;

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
    public string? Prism1R { get; set; }

    /// <summary>
    /// base1R
    /// </summary>
    public string? Base1R { get; set; }

    /// <summary>
    /// prism2R
    /// </summary>
    public string? Prism2R { get; set; }

    /// <summary>
    /// base2R
    /// </summary>
    public string? Base2R { get; set; }

    /// <summary>
    /// etR
    /// </summary>
    public string? EtR { get; set; }

    /// <summary>
    /// bcR
    /// </summary>
    public string? BcR { get; set; }

    /// <summary>
    /// decenterR
    /// </summary>
    public string? DecenterR { get; set; }

    /// <summary>
    /// angleR
    /// </summary>
    public string? AngleR { get; set; }

    /// <summary>
    /// distanceR
    /// </summary>
    public string? DistanceR { get; set; }

    /// <summary>
    /// thicknessR
    /// </summary>
    public string? ThicknessR { get; set; }

    /// <summary>
    /// colourR
    /// </summary>
    public string? ColourR { get; set; }

    /// <summary>
    /// intermediateDistanceR
    /// </summary>
    public string? IntermediateDistanceR { get; set; }

    /// <summary>
    /// readingDistanceR
    /// </summary>
    public string? ReadingDistanceR { get; set; }

    /// <summary>
    /// vertexDistanceR
    /// </summary>
    public string? VertexDistanceR { get; set; }

    /// <summary>
    /// wrapAngleR
    /// </summary>
    public string? WrapAngleR { get; set; }

    /// <summary>
    /// tiltAngleR
    /// </summary>
    public string? TiltAngleR { get; set; }

    /// <summary>
    /// pdR
    /// </summary>
    public decimal? PdR { get; set; }

    /// <summary>
    /// eyePointR
    /// </summary>
    public string? EyePointR { get; set; }

    /// <summary>
    /// freamDataBoxAR
    /// </summary>
    public string? FreamDataBoxAR { get; set; }

    /// <summary>
    /// freamDataBoxBR
    /// </summary>
    public string? FreamDataBoxBR { get; set; }

    /// <summary>
    /// freamDataBoxEDR
    /// </summary>
    public string? FreamDataBoxEDR { get; set; }

    /// <summary>
    /// dblR
    /// </summary>
    public decimal? DblR { get; set; }

    /// <summary>
    /// mirrorCoatingR
    /// </summary>
    public string? MirrorCoatingR { get; set; }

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
    public string? Prism1L { get; set; }

    /// <summary>
    /// base1L
    /// </summary>
    public string? Base1L { get; set; }

    /// <summary>
    /// prism2L
    /// </summary>
    public string? Prism2L { get; set; }

    /// <summary>
    /// base2L
    /// </summary>
    public string? Base2L { get; set; }

    /// <summary>
    /// etL
    /// </summary>
    public string? EtL { get; set; }

    /// <summary>
    /// bcL
    /// </summary>
    public string? BcL { get; set; }

    /// <summary>
    /// decenterL
    /// </summary>
    public string? DecenterL { get; set; }

    /// <summary>
    /// angleL
    /// </summary>
    public string? AngleL { get; set; }

    /// <summary>
    /// distanceL
    /// </summary>
    public string? DistanceL { get; set; }

    /// <summary>
    /// thicknessL
    /// </summary>
    public string? ThicknessL { get; set; }

    /// <summary>
    /// colourL
    /// </summary>
    public string? ColourL { get; set; }

    /// <summary>
    /// intermediateDistanceL
    /// </summary>
    public string? IntermediateDistanceL { get; set; }

    /// <summary>
    /// readingDistanceL
    /// </summary>
    public string? ReadingDistanceL { get; set; }

    /// <summary>
    /// vertexDistanceL
    /// </summary>
    public string? VertexDistanceL { get; set; }

    /// <summary>
    /// wrapAngleL
    /// </summary>
    public string? WrapAngleL { get; set; }

    /// <summary>
    /// tiltAngleL
    /// </summary>
    public string? TiltAngleL { get; set; }

    /// <summary>
    /// pdL
    /// </summary>
    public decimal? PdL { get; set; }

    /// <summary>
    /// eyePointL
    /// </summary>
    public string? EyePointL { get; set; }

    /// <summary>
    /// freamDataBoxAL
    /// </summary>
    public string? FreamDataBoxAL { get; set; }

    /// <summary>
    /// freamDataBoxBL
    /// </summary>
    public string? FreamDataBoxBL { get; set; }

    /// <summary>
    /// freamDataBoxEDL
    /// </summary>
    public string? FreamDataBoxEDL { get; set; }

    /// <summary>
    /// dblL
    /// </summary>
    public decimal? DblL { get; set; }

    /// <summary>
    /// mirrorCoatingL
    /// </summary>
    public string? MirrorCoatingL { get; set; }

    /// <summary>
    /// remark
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 转换为领域数据
    /// </summary>
    /// <returns>装箱单领域数据</returns>
    public PackingSlipData ToData()
    {
        return new PackingSlipData
        {
            OrderNumber = OrderNumber,
            CustomerOrderNumber = CustomerOrderNumber,
            StoreCode = StoreCode,
            Orderer = Orderer,
            Brand = Brand,
            Coating = Coating,
            Uv = Uv,
            Hard = Hard,
            SalesLensCodeR = SalesLensCodeR,
            SalesLensNameR = SalesLensNameR,
            IsRxR = IsRxR,
            DiameterR = DiameterR,
            QtyR = QtyR,
            SphR = SphR,
            CylR = CylR,
            AxisR = AxisR,
            AddR = AddR,
            Prism1R = Prism1R,
            Base1R = Base1R,
            Prism2R = Prism2R,
            Base2R = Base2R,
            EtR = EtR,
            BcR = BcR,
            DecenterR = DecenterR,
            AngleR = AngleR,
            DistanceR = DistanceR,
            ThicknessR = ThicknessR,
            ColourR = ColourR,
            IntermediateDistanceR = IntermediateDistanceR,
            ReadingDistanceR = ReadingDistanceR,
            VertexDistanceR = VertexDistanceR,
            WrapAngleR = WrapAngleR,
            TiltAngleR = TiltAngleR,
            PdR = PdR,
            EyePointR = EyePointR,
            FreamDataBoxAR = FreamDataBoxAR,
            FreamDataBoxBR = FreamDataBoxBR,
            FreamDataBoxEDR = FreamDataBoxEDR,
            DblR = DblR,
            MirrorCoatingR = MirrorCoatingR,
            SalesLensCodeL = SalesLensCodeL,
            SalesLensNameL = SalesLensNameL,
            IsRxL = IsRxL,
            DiameterL = DiameterL,
            QtyL = QtyL,
            SphL = SphL,
            CylL = CylL,
            AxisL = AxisL,
            AddL = AddL,
            Prism1L = Prism1L,
            Base1L = Base1L,
            Prism2L = Prism2L,
            Base2L = Base2L,
            EtL = EtL,
            BcL = BcL,
            DecenterL = DecenterL,
            AngleL = AngleL,
            DistanceL = DistanceL,
            ThicknessL = ThicknessL,
            ColourL = ColourL,
            IntermediateDistanceL = IntermediateDistanceL,
            ReadingDistanceL = ReadingDistanceL,
            VertexDistanceL = VertexDistanceL,
            WrapAngleL = WrapAngleL,
            TiltAngleL = TiltAngleL,
            PdL = PdL,
            EyePointL = EyePointL,
            FreamDataBoxAL = FreamDataBoxAL,
            FreamDataBoxBL = FreamDataBoxBL,
            FreamDataBoxEDL = FreamDataBoxEDL,
            DblL = DblL,
            MirrorCoatingL = MirrorCoatingL,
            Remark = Remark,
        };
    }
}
