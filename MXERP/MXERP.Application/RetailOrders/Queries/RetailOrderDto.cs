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
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 传出区(可空)
    /// </summary>
    public string? OutArea { get; set; }

    /// <summary>
    /// 流水号(可空)
    /// </summary>
    public string? SequenceNumber { get; set; }

    /// <summary>
    /// 香港单号(可空)
    /// </summary>
    public string? HkNumber { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 跟单条码(可空)
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// 拟出货
    /// </summary>
    public int OutGood { get; set; }

    /// <summary>
    /// 拟出时段(可空)
    /// </summary>
    public string? OutGoodTime { get; set; }

    /// <summary>
    /// 材料(可空)
    /// </summary>
    public string? Material { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; set; }

    /// <summary>
    /// 门店编码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 门店城市编码
    /// </summary>
    public string StoreCityCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户分组编码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 散镜订单明细Id(可空)
    /// </summary>
    public long? RetailOrderItemIdR { get; set; }

    /// <summary>
    /// 右眼: 销售产品Id(可空)
    /// </summary>
    public long? SalesSpuIdR { get; set; }

    /// <summary>
    /// 右眼: 销售产品编码
    /// </summary>
    public string SalesSpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 销售产品名称
    /// </summary>
    public string SalesSpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescriptionR { get; set; }

    /// <summary>
    /// 右眼: 销售产品包装信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfoR { get; set; }

    /// <summary>
    /// 右眼: 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuIdR { get; set; }

    /// <summary>
    /// 右眼: 客人产品编码(可空)
    /// </summary>
    public string? CustomerSpuCodeR { get; set; }

    /// <summary>
    /// 右眼: 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumberR { get; set; }

    /// <summary>
    /// 右眼: 品牌Id(可空)
    /// </summary>
    public long? BrandIdR { get; set; }

    /// <summary>
    /// 右眼: 品牌编码(可空)
    /// </summary>
    public string? BrandCodeR { get; set; }

    /// <summary>
    /// 右眼: 品牌名称(可空)
    /// </summary>
    public string? BrandNameR { get; set; }

    /// <summary>
    /// 右眼: 产品Id(可空)
    /// </summary>
    public long? SpuIdR { get; set; }

    /// <summary>
    /// 右眼: 产品编码
    /// </summary>
    public string SpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 产品名称
    /// </summary>
    public string SpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 产品描述(可空)
    /// </summary>
    public string? SpuDescriptionR { get; set; }

    /// <summary>
    /// 右眼: 供应商Id(可空)
    /// </summary>
    public long? SupplierIdR { get; set; }

    /// <summary>
    /// 右眼: 供应商编码
    /// </summary>
    public string SupplierCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 供应商名称
    /// </summary>
    public string SupplierNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 供应商编号(可空)
    /// </summary>
    public string? SupplierNumberR { get; set; }

    /// <summary>
    /// 右眼: 仓库Id(可空)
    /// </summary>
    public long? WarehouseIdR { get; set; }

    /// <summary>
    /// 右眼: 仓库编码
    /// </summary>
    public string WarehouseCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 仓库名称
    /// </summary>
    public string WarehouseNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼: 球镜度数(SPH)
    /// </summary>
    public int SphR { get; set; }

    /// <summary>
    /// 右眼: 柱镜度数(CYL)
    /// </summary>
    public int CylR { get; set; }

    /// <summary>
    /// 右眼: 下加光(ADD)(可空)
    /// </summary>
    public int? AddR { get; set; }

    /// <summary>
    /// 右眼: 直径(可空)
    /// </summary>
    public int? DiameterR { get; set; }

    /// <summary>
    /// 右眼: 轴位(AXIS)(可空)
    /// </summary>
    public int? AxisR { get; set; }

    /// <summary>
    /// 右眼: 瞳距(PD)(可空)
    /// </summary>
    public double? PdR { get; set; }

    /// <summary>
    /// 右眼: 中心高度(PH)(可空)
    /// </summary>
    public double? PhR { get; set; }

    /// <summary>
    /// 右眼: 基弧(BASE)(可空)
    /// </summary>
    public string? BaseR { get; set; }

    /// <summary>
    /// 右眼: 中心厚度(可空)
    /// </summary>
    public double? CenterThicknessR { get; set; }

    /// <summary>
    /// 右眼: 刀边(可空)
    /// </summary>
    public bool? KnifeSideR { get; set; }

    /// <summary>
    /// 右眼: 移中心(可空)
    /// </summary>
    public string? DecenterR { get; set; }

    /// <summary>
    /// 右眼: 棱镜度(可空)
    /// </summary>
    public string? PrismR { get; set; }

    /// <summary>
    /// 右眼: 货架位(可空)
    /// </summary>
    public string? ShelfR { get; set; }

    /// <summary>
    /// 右眼: 数量
    /// </summary>
    public double QtyR { get; set; }

    /// <summary>
    /// 右眼: 已出库数量
    /// </summary>
    public double LeaveStockQtyR { get; set; }

    /// <summary>
    /// 左眼: 散镜订单明细Id(可空)
    /// </summary>
    public long? RetailOrderItemIdL { get; set; }

    /// <summary>
    /// 左眼: 销售产品Id(可空)
    /// </summary>
    public long? SalesSpuIdL { get; set; }

    /// <summary>
    /// 左眼: 销售产品编码
    /// </summary>
    public string SalesSpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 销售产品名称
    /// </summary>
    public string SalesSpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescriptionL { get; set; }

    /// <summary>
    /// 左眼: 销售产品包装信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfoL { get; set; }

    /// <summary>
    /// 左眼: 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuIdL { get; set; }

    /// <summary>
    /// 左眼: 客人产品编码(可空)
    /// </summary>
    public string? CustomerSpuCodeL { get; set; }

    /// <summary>
    /// 左眼: 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumberL { get; set; }

    /// <summary>
    /// 左眼: 品牌Id(可空)
    /// </summary>
    public long? BrandIdL { get; set; }

    /// <summary>
    /// 左眼: 品牌编码(可空)
    /// </summary>
    public string? BrandCodeL { get; set; }

    /// <summary>
    /// 左眼: 品牌名称(可空)
    /// </summary>
    public string? BrandNameL { get; set; }

    /// <summary>
    /// 左眼: 产品Id(可空)
    /// </summary>
    public long? SpuIdL { get; set; }

    /// <summary>
    /// 左眼: 产品编码
    /// </summary>
    public string SpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 产品名称
    /// </summary>
    public string SpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 产品描述(可空)
    /// </summary>
    public string? SpuDescriptionL { get; set; }

    /// <summary>
    /// 左眼: 供应商Id(可空)
    /// </summary>
    public long? SupplierIdL { get; set; }

    /// <summary>
    /// 左眼: 供应商编码
    /// </summary>
    public string SupplierCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 供应商名称
    /// </summary>
    public string SupplierNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 供应商编号(可空)
    /// </summary>
    public string? SupplierNumberL { get; set; }

    /// <summary>
    /// 左眼: 仓库Id(可空)
    /// </summary>
    public long? WarehouseIdL { get; set; }

    /// <summary>
    /// 左眼: 仓库编码
    /// </summary>
    public string WarehouseCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 仓库名称
    /// </summary>
    public string WarehouseNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼: 球镜度数(SPH)
    /// </summary>
    public int SphL { get; set; }

    /// <summary>
    /// 左眼: 柱镜度数(CYL)
    /// </summary>
    public int CylL { get; set; }

    /// <summary>
    /// 左眼: 下加光(ADD)(可空)
    /// </summary>
    public int? AddL { get; set; }

    /// <summary>
    /// 左眼: 直径(可空)
    /// </summary>
    public int? DiameterL { get; set; }

    /// <summary>
    /// 左眼: 轴位(AXIS)(可空)
    /// </summary>
    public int? AxisL { get; set; }

    /// <summary>
    /// 左眼: 瞳距(PD)(可空)
    /// </summary>
    public double? PdL { get; set; }

    /// <summary>
    /// 左眼: 中心高度(PH)(可空)
    /// </summary>
    public double? PhL { get; set; }

    /// <summary>
    /// 左眼: 基弧(BASE)(可空)
    /// </summary>
    public string? BaseL { get; set; }

    /// <summary>
    /// 左眼: 中心厚度(可空)
    /// </summary>
    public double? CenterThicknessL { get; set; }

    /// <summary>
    /// 左眼: 刀边(可空)
    /// </summary>
    public bool? KnifeSideL { get; set; }

    /// <summary>
    /// 左眼: 移中心(可空)
    /// </summary>
    public string? DecenterL { get; set; }

    /// <summary>
    /// 左眼: 棱镜度(可空)
    /// </summary>
    public string? PrismL { get; set; }

    /// <summary>
    /// 左眼: 货架位(可空)
    /// </summary>
    public string? ShelfL { get; set; }

    /// <summary>
    /// 左眼: 数量
    /// </summary>
    public double QtyL { get; set; }

    /// <summary>
    /// 左眼: 已出库数量
    /// </summary>
    public double LeaveStockQtyL { get; set; }

    /// <summary>
    /// 焗色(可空)
    /// </summary>
    public string? Coating { get; set; }

    /// <summary>
    /// 茶色(可空)
    /// </summary>
    public string? TintingColor { get; set; }

    /// <summary>
    /// 水银(可空)
    /// </summary>
    public string? Mirror { get; set; }

    /// <summary>
    /// 染色(可空)
    /// </summary>
    public string? TintingCode { get; set; }

    /// <summary>
    /// 染色名称(可空)
    /// </summary>
    public string? TintingName { get; set; }

    /// <summary>
    /// UV(可空)
    /// </summary>
    public bool? Uv { get; set; }

    /// <summary>
    /// 加硬(可空)
    /// </summary>
    public bool? Hard { get; set; }

    /// <summary>
    /// 抛光(可空)
    /// </summary>
    public bool? Polish { get; set; }

    /// <summary>
    /// 彩边(可空)
    /// </summary>
    public string? Auro { get; set; }

    /// <summary>
    /// 裁型/车边(可空)
    /// </summary>
    public string? Edge { get; set; }

    /// <summary>
    /// 开坑(可空)
    /// </summary>
    public string? SuperHole { get; set; }

    /// <summary>
    /// 批花(可空)
    /// </summary>
    public string? Special { get; set; }

    /// <summary>
    /// 批花代号(可空)
    /// </summary>
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 钻孔(可空)
    /// </summary>
    public string? ZuanKong { get; set; }

    /// <summary>
    /// 镜架(可空)
    /// </summary>
    public string? Frame { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 是否已打印
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// 打印人Id(可空)
    /// </summary>
    public long? PrinterId { get; set; }

    /// <summary>
    /// 打印人姓名(可空)
    /// </summary>
    public string? Printer { get; set; }

    /// <summary>
    /// 打印时间(可空)
    /// </summary>
    public DateTime? PrintedTime { get; set; }

    /// <summary>
    /// 审核人Id(可空)
    /// </summary>
    public long? CheckerId { get; set; }

    /// <summary>
    /// 审核人姓名(可空)
    /// </summary>
    public string? Checker { get; set; }

    /// <summary>
    /// 审核时间(可空)
    /// </summary>
    public DateTime? CheckedTime { get; set; }

    /// <summary>
    /// 完成人Id(可空)
    /// </summary>
    public long? FinisherId { get; set; }

    /// <summary>
    /// 完成人姓名(可空)
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 取消人Id(可空)
    /// </summary>
    public long? CancelerId { get; set; }

    /// <summary>
    /// 取消人姓名(可空)
    /// </summary>
    public string? Canceler { get; set; }

    /// <summary>
    /// 取消时间(可空)
    /// </summary>
    public DateTime? CanceledTime { get; set; }

    /// <summary>
    /// 备注(可空)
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
    public decimal SphRDecimal => Math.Round(SphR / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// CYL(R) 折算成度数
    /// </summary>
    public decimal CylRDecimal => Math.Round(CylR / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// ADD(R) 折算成度数
    /// </summary>
    public decimal AddRDecimal => Math.Round((AddR ?? 0) / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// SPH(L) 折算成度数
    /// </summary>
    public decimal SphLDecimal => Math.Round(SphL / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// CYL(L) 折算成度数
    /// </summary>
    public decimal CylLDecimal => Math.Round(CylL / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// ADD(L) 折算成度数
    /// </summary>
    public decimal AddLDecimal => Math.Round((AddL ?? 0) / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// 跟单条码纯数字(可空)
    /// </summary>
    public string? DocumentaryBarCodeNumber =>
        DocumentaryBarCode.IsNullOrWhiteSpace()
            ? null
            : long.TryParse(DocumentaryBarCode, out _) ? DocumentaryBarCode : null;

    /// <summary>
    /// 当前跟踪记录(可空: 取创建时间最大的一条)
    /// </summary>
    public RetailOrderTrackingDto? CurrentRetailOrderTracking =>
        RetailOrderTrackings.OrderBy(x => x.CreationTime).LastOrDefault();
}
