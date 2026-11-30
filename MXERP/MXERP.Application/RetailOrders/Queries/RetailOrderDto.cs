using MXERP.Application.AuditLogs.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 散镜订单响应: 与 Java 侧 RetailOrderResponse 字段一致
/// <para>R/L 两眼字段平铺(对应 Java 的 SalesSpuIdR / SphL 等命名)。</para>
/// </summary>
public sealed class RetailOrderDto : AuditedEntityDto
{
    /// <summary>
    /// Number
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// OutArea
    /// </summary>
    public string? OutArea { get; set; }

    /// <summary>
    /// SequenceNumber
    /// </summary>
    public string? SequenceNumber { get; set; }

    /// <summary>
    /// HkNumber
    /// </summary>
    public string? HkNumber { get; set; }

    /// <summary>
    /// CustomerOrderNumber
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// CustomerPONumber
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// DocumentaryBarCode
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// OutGood
    /// </summary>
    public int OutGood { get; set; }

    /// <summary>
    /// OutGoodTime
    /// </summary>
    public string? OutGoodTime { get; set; }

    /// <summary>
    /// Material
    /// </summary>
    public string? Material { get; set; }

    /// <summary>
    /// StoreId
    /// </summary>
    public long StoreId { get; set; }

    /// <summary>
    /// StoreCode
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// StoreName
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// StoreCityCode
    /// </summary>
    public string StoreCityCode { get; set; } = string.Empty;

    /// <summary>
    /// CompanyId
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// CompanyCode
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// CompanyName
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// RetailOrderItemIdR
    /// </summary>
    public long? RetailOrderItemIdR { get; set; }

    /// <summary>
    /// SalesSpuIdR
    /// </summary>
    public long? SalesSpuIdR { get; set; }

    /// <summary>
    /// SalesSpuCodeR
    /// </summary>
    public string SalesSpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// SalesSpuNameR
    /// </summary>
    public string SalesSpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// SalesSpuDescriptionR
    /// </summary>
    public string? SalesSpuDescriptionR { get; set; }

    /// <summary>
    /// SalesSpuPacketInfoR
    /// </summary>
    public string? SalesSpuPacketInfoR { get; set; }

    /// <summary>
    /// CustomerSpuIdR
    /// </summary>
    public long? CustomerSpuIdR { get; set; }

    /// <summary>
    /// CustomerSpuCodeR
    /// </summary>
    public string? CustomerSpuCodeR { get; set; }

    /// <summary>
    /// CustomerSpuBagNumberR
    /// </summary>
    public string? CustomerSpuBagNumberR { get; set; }

    /// <summary>
    /// BrandIdR
    /// </summary>
    public long? BrandIdR { get; set; }

    /// <summary>
    /// BrandCodeR
    /// </summary>
    public string? BrandCodeR { get; set; }

    /// <summary>
    /// BrandNameR
    /// </summary>
    public string? BrandNameR { get; set; }

    /// <summary>
    /// SpuIdR
    /// </summary>
    public long? SpuIdR { get; set; }

    /// <summary>
    /// SpuCodeR
    /// </summary>
    public string SpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// SpuNameR
    /// </summary>
    public string SpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// SpuDescriptionR
    /// </summary>
    public string? SpuDescriptionR { get; set; }

    /// <summary>
    /// SupplierIdR
    /// </summary>
    public long? SupplierIdR { get; set; }

    /// <summary>
    /// SupplierCodeR
    /// </summary>
    public string SupplierCodeR { get; set; } = string.Empty;

    /// <summary>
    /// SupplierNameR
    /// </summary>
    public string SupplierNameR { get; set; } = string.Empty;

    /// <summary>
    /// SupplierNumberR
    /// </summary>
    public string? SupplierNumberR { get; set; }

    /// <summary>
    /// WarehouseIdR
    /// </summary>
    public long? WarehouseIdR { get; set; }

    /// <summary>
    /// WarehouseCodeR
    /// </summary>
    public string WarehouseCodeR { get; set; } = string.Empty;

    /// <summary>
    /// WarehouseNameR
    /// </summary>
    public string WarehouseNameR { get; set; } = string.Empty;

    /// <summary>
    /// SphR
    /// </summary>
    public int SphR { get; set; }

    /// <summary>
    /// CylR
    /// </summary>
    public int CylR { get; set; }

    /// <summary>
    /// AddR
    /// </summary>
    public int? AddR { get; set; }

    /// <summary>
    /// DiameterR
    /// </summary>
    public int? DiameterR { get; set; }

    /// <summary>
    /// AxisR
    /// </summary>
    public int? AxisR { get; set; }

    /// <summary>
    /// PdR
    /// </summary>
    public double? PdR { get; set; }

    /// <summary>
    /// PhR
    /// </summary>
    public double? PhR { get; set; }

    /// <summary>
    /// BaseR
    /// </summary>
    public string? BaseR { get; set; }

    /// <summary>
    /// CenterThicknessR
    /// </summary>
    public double? CenterThicknessR { get; set; }

    /// <summary>
    /// KnifeSideR
    /// </summary>
    public bool? KnifeSideR { get; set; }

    /// <summary>
    /// DecenterR
    /// </summary>
    public string? DecenterR { get; set; }

    /// <summary>
    /// PrismR
    /// </summary>
    public string? PrismR { get; set; }

    /// <summary>
    /// ShelfR
    /// </summary>
    public string? ShelfR { get; set; }

    /// <summary>
    /// QtyR
    /// </summary>
    public double QtyR { get; set; }

    /// <summary>
    /// LeaveStockQtyR
    /// </summary>
    public double LeaveStockQtyR { get; set; }

    /// <summary>
    /// RetailOrderItemIdL
    /// </summary>
    public long? RetailOrderItemIdL { get; set; }

    /// <summary>
    /// SalesSpuIdL
    /// </summary>
    public long? SalesSpuIdL { get; set; }

    /// <summary>
    /// SalesSpuCodeL
    /// </summary>
    public string SalesSpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// SalesSpuNameL
    /// </summary>
    public string SalesSpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// SalesSpuDescriptionL
    /// </summary>
    public string? SalesSpuDescriptionL { get; set; }

    /// <summary>
    /// SalesSpuPacketInfoL
    /// </summary>
    public string? SalesSpuPacketInfoL { get; set; }

    /// <summary>
    /// CustomerSpuIdL
    /// </summary>
    public long? CustomerSpuIdL { get; set; }

    /// <summary>
    /// CustomerSpuCodeL
    /// </summary>
    public string? CustomerSpuCodeL { get; set; }

    /// <summary>
    /// CustomerSpuBagNumberL
    /// </summary>
    public string? CustomerSpuBagNumberL { get; set; }

    /// <summary>
    /// BrandIdL
    /// </summary>
    public long? BrandIdL { get; set; }

    /// <summary>
    /// BrandCodeL
    /// </summary>
    public string? BrandCodeL { get; set; }

    /// <summary>
    /// BrandNameL
    /// </summary>
    public string? BrandNameL { get; set; }

    /// <summary>
    /// SpuIdL
    /// </summary>
    public long? SpuIdL { get; set; }

    /// <summary>
    /// SpuCodeL
    /// </summary>
    public string SpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// SpuNameL
    /// </summary>
    public string SpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// SpuDescriptionL
    /// </summary>
    public string? SpuDescriptionL { get; set; }

    /// <summary>
    /// SupplierIdL
    /// </summary>
    public long? SupplierIdL { get; set; }

    /// <summary>
    /// SupplierCodeL
    /// </summary>
    public string SupplierCodeL { get; set; } = string.Empty;

    /// <summary>
    /// SupplierNameL
    /// </summary>
    public string SupplierNameL { get; set; } = string.Empty;

    /// <summary>
    /// SupplierNumberL
    /// </summary>
    public string? SupplierNumberL { get; set; }

    /// <summary>
    /// WarehouseIdL
    /// </summary>
    public long? WarehouseIdL { get; set; }

    /// <summary>
    /// WarehouseCodeL
    /// </summary>
    public string WarehouseCodeL { get; set; } = string.Empty;

    /// <summary>
    /// WarehouseNameL
    /// </summary>
    public string WarehouseNameL { get; set; } = string.Empty;

    /// <summary>
    /// SphL
    /// </summary>
    public int SphL { get; set; }

    /// <summary>
    /// CylL
    /// </summary>
    public int CylL { get; set; }

    /// <summary>
    /// AddL
    /// </summary>
    public int? AddL { get; set; }

    /// <summary>
    /// DiameterL
    /// </summary>
    public int? DiameterL { get; set; }

    /// <summary>
    /// AxisL
    /// </summary>
    public int? AxisL { get; set; }

    /// <summary>
    /// PdL
    /// </summary>
    public double? PdL { get; set; }

    /// <summary>
    /// PhL
    /// </summary>
    public double? PhL { get; set; }

    /// <summary>
    /// BaseL
    /// </summary>
    public string? BaseL { get; set; }

    /// <summary>
    /// CenterThicknessL
    /// </summary>
    public double? CenterThicknessL { get; set; }

    /// <summary>
    /// KnifeSideL
    /// </summary>
    public bool? KnifeSideL { get; set; }

    /// <summary>
    /// DecenterL
    /// </summary>
    public string? DecenterL { get; set; }

    /// <summary>
    /// PrismL
    /// </summary>
    public string? PrismL { get; set; }

    /// <summary>
    /// ShelfL
    /// </summary>
    public string? ShelfL { get; set; }

    /// <summary>
    /// QtyL
    /// </summary>
    public double QtyL { get; set; }

    /// <summary>
    /// LeaveStockQtyL
    /// </summary>
    public double LeaveStockQtyL { get; set; }

    /// <summary>
    /// Coating
    /// </summary>
    public string? Coating { get; set; }

    /// <summary>
    /// TintingColor
    /// </summary>
    public string? TintingColor { get; set; }

    /// <summary>
    /// Mirror
    /// </summary>
    public string? Mirror { get; set; }

    /// <summary>
    /// TintingCode
    /// </summary>
    public string? TintingCode { get; set; }

    /// <summary>
    /// TintingName
    /// </summary>
    public string? TintingName { get; set; }

    /// <summary>
    /// Uv
    /// </summary>
    public bool? Uv { get; set; }

    /// <summary>
    /// Hard
    /// </summary>
    public bool? Hard { get; set; }

    /// <summary>
    /// Polish
    /// </summary>
    public bool? Polish { get; set; }

    /// <summary>
    /// Auro
    /// </summary>
    public string? Auro { get; set; }

    /// <summary>
    /// Edge
    /// </summary>
    public string? Edge { get; set; }

    /// <summary>
    /// SuperHole
    /// </summary>
    public string? SuperHole { get; set; }

    /// <summary>
    /// Special
    /// </summary>
    public string? Special { get; set; }

    /// <summary>
    /// SpecialCode
    /// </summary>
    public string? SpecialCode { get; set; }

    /// <summary>
    /// ZuanKong
    /// </summary>
    public string? ZuanKong { get; set; }

    /// <summary>
    /// Frame
    /// </summary>
    public string? Frame { get; set; }

    /// <summary>
    /// Status
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// IsPrinted
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// PrintedBy
    /// </summary>
    public long? PrintedBy { get; set; }

    /// <summary>
    /// PrintedByName
    /// </summary>
    public string? PrintedByName { get; set; }

    /// <summary>
    /// PrintedOn
    /// </summary>
    public DateTime? PrintedOn { get; set; }

    /// <summary>
    /// CheckedBy
    /// </summary>
    public long? CheckedBy { get; set; }

    /// <summary>
    /// CheckedByName
    /// </summary>
    public string? CheckedByName { get; set; }

    /// <summary>
    /// CheckedOn
    /// </summary>
    public DateTime? CheckedOn { get; set; }

    /// <summary>
    /// FinishedBy
    /// </summary>
    public long? FinishedBy { get; set; }

    /// <summary>
    /// FinishedByName
    /// </summary>
    public string? FinishedByName { get; set; }

    /// <summary>
    /// FinishedOn
    /// </summary>
    public DateTime? FinishedOn { get; set; }

    /// <summary>
    /// CanceledBy
    /// </summary>
    public long? CanceledBy { get; set; }

    /// <summary>
    /// CanceledByName
    /// </summary>
    public string? CanceledByName { get; set; }

    /// <summary>
    /// CanceledOn
    /// </summary>
    public DateTime? CanceledOn { get; set; }

    /// <summary>
    /// Remark
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 散镜订单跟踪列表
    /// </summary>
    public List<RetailOrderTrackingDto> RetailOrderTrackings { get; set; } = [];

    /// <summary>
    /// 审计日志
    /// </summary>
    public List<AuditLogDto> AuditLogs { get; set; } = [];

    /// <summary>
    /// SPH(R) 折算成度数
    /// </summary>
    public decimal GetSphRDecimal() => Math.Round(SphR / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// CYL(R) 折算成度数
    /// </summary>
    public decimal GetCylRDecimal() => Math.Round(CylR / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// ADD(R) 折算成度数
    /// </summary>
    public decimal GetAddRDecimal() => Math.Round((AddR ?? 0) / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// SPH(L) 折算成度数
    /// </summary>
    public decimal GetSphLDecimal() => Math.Round(SphL / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// CYL(L) 折算成度数
    /// </summary>
    public decimal GetCylLDecimal() => Math.Round(CylL / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// ADD(L) 折算成度数
    /// </summary>
    public decimal GetAddLDecimal() => Math.Round((AddL ?? 0) / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// 跟单条码纯数字(可空)
    /// </summary>
    public string? GetDocumentaryBarCodeNumber()
    {
        if (string.IsNullOrWhiteSpace(DocumentaryBarCode))
        {
            return null;
        }

        return long.TryParse(DocumentaryBarCode, out _) ? DocumentaryBarCode : null;
    }

    /// <summary>
    /// 当前跟踪记录(可空: 取创建时间最大的一条)
    /// </summary>
    public RetailOrderTrackingDto? GetCurrentRetailOrderTracking()
    {
        return RetailOrderTrackings.OrderBy(x => x.CreationTime).LastOrDefault();
    }
}
