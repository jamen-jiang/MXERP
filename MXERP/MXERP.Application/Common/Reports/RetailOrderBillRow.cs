namespace MXERP.Application.Common.Reports;

/// <summary>
/// 散镜订单捡料单行: 列名与 wwwroot/Reports/RetailOrderBill.frx 的 Bills 数据源逐字一致
/// <para>R/L 两眼字段平铺, 与 Java 侧 RetailOrderResponse 的 R/L 命名保持一致。</para>
/// </summary>
public sealed class RetailOrderBillRow
{
    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 传出区
    /// </summary>
    public string? OutArea { get; set; }

    /// <summary>
    /// 流水号
    /// </summary>
    public string? SequenceNumber { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 跟单条码
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// 拟出货
    /// </summary>
    public int OutGood { get; set; }

    /// <summary>
    /// 拟出货时段
    /// </summary>
    public string? OutGoodTime { get; set; }

    /// <summary>
    /// 材质
    /// </summary>
    public string? Material { get; set; }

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
    /// 公司编码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品编码(右)
    /// </summary>
    public string SalesSpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称(右)
    /// </summary>
    public string SalesSpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述(右)
    /// </summary>
    public string? SalesSpuDescriptionR { get; set; }

    /// <summary>
    /// 销售产品包装信息(右)
    /// </summary>
    public string? SalesSpuPacketInfoR { get; set; }

    /// <summary>
    /// 客人产品编码(右)
    /// </summary>
    public string? CustomerSpuCodeR { get; set; }

    /// <summary>
    /// 客人产品名称(右)
    /// </summary>
    public string? CustomerSpuNameR { get; set; }

    /// <summary>
    /// 客人产品镜袋号(右)
    /// </summary>
    public string? CustomerSpuBagNumberR { get; set; }

    /// <summary>
    /// 品牌编码(右)
    /// </summary>
    public string? BrandCodeR { get; set; }

    /// <summary>
    /// 品牌名称(右)
    /// </summary>
    public string? BrandNameR { get; set; }

    /// <summary>
    /// 产品编码(右)
    /// </summary>
    public string SpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称(右)
    /// </summary>
    public string SpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述(右)
    /// </summary>
    public string? SpuDescriptionR { get; set; }

    /// <summary>
    /// 供应商编码(右)
    /// </summary>
    public string SupplierCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称(右)
    /// </summary>
    public string SupplierNameR { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编号(右)
    /// </summary>
    public string? SupplierNumberR { get; set; }

    /// <summary>
    /// 仓库编码(右)
    /// </summary>
    public string WarehouseCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称(右)
    /// </summary>
    public string WarehouseNameR { get; set; } = string.Empty;

    /// <summary>
    /// 度数类型(右)
    /// </summary>
    public string? DegreesTypeR { get; set; }

    /// <summary>
    /// 球镜(右)
    /// </summary>
    public int SPHR { get; set; }

    /// <summary>
    /// 球镜折算度数(右)
    /// </summary>
    public decimal SPHRDecimal { get; set; }

    /// <summary>
    /// 柱镜(右)
    /// </summary>
    public int CYLR { get; set; }

    /// <summary>
    /// 柱镜折算度数(右)
    /// </summary>
    public decimal CYLRDecimal { get; set; }

    /// <summary>
    /// 下加光(右)
    /// </summary>
    public int ADDR { get; set; }

    /// <summary>
    /// 下加光折算度数(右)
    /// </summary>
    public decimal ADDRDecimal { get; set; }

    /// <summary>
    /// 直径(右)
    /// </summary>
    public int DiameterR { get; set; }

    /// <summary>
    /// 轴位(右)
    /// </summary>
    public int AXISR { get; set; }

    /// <summary>
    /// 瞳距(右)
    /// </summary>
    public double PDR { get; set; }

    /// <summary>
    /// 瞳高(右)
    /// </summary>
    public double PHR { get; set; }

    /// <summary>
    /// 基弧(右)
    /// </summary>
    public string? BaseR { get; set; }

    /// <summary>
    /// 中心厚度(右)
    /// </summary>
    public double CenterThicknessR { get; set; }

    /// <summary>
    /// 刀边(右)
    /// </summary>
    public bool KnifeSideR { get; set; }

    /// <summary>
    /// 移中心(右)
    /// </summary>
    public string? DecenterR { get; set; }

    /// <summary>
    /// 棱镜(右)
    /// </summary>
    public string? PrismR { get; set; }

    /// <summary>
    /// 镜架(右)
    /// </summary>
    public string? ShelfR { get; set; }


    /// <summary>
    /// 数量(右)
    /// </summary>
    public int QtyR { get; set; }

    /// <summary>
    /// 销售产品编码(左)
    /// </summary>
    public string SalesSpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称(左)
    /// </summary>
    public string SalesSpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述(左)
    /// </summary>
    public string? SalesSpuDescriptionL { get; set; }

    /// <summary>
    /// 销售产品包装信息(左)
    /// </summary>
    public string? SalesSpuPacketInfoL { get; set; }

    /// <summary>
    /// 客人产品编码(左)
    /// </summary>
    public string? CustomerSpuCodeL { get; set; }

    /// <summary>
    /// 客人产品名称(左)
    /// </summary>
    public string? CustomerSpuNameL { get; set; }

    /// <summary>
    /// 客人产品镜袋号(左)
    /// </summary>
    public string? CustomerSpuBagNumberL { get; set; }

    /// <summary>
    /// 品牌编码(左)
    /// </summary>
    public string? BrandCodeL { get; set; }

    /// <summary>
    /// 品牌名称(左)
    /// </summary>
    public string? BrandNameL { get; set; }

    /// <summary>
    /// 产品编码(左)
    /// </summary>
    public string SpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称(左)
    /// </summary>
    public string SpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述(左)
    /// </summary>
    public string? SpuDescriptionL { get; set; }

    /// <summary>
    /// 供应商编码(左)
    /// </summary>
    public string SupplierCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称(左)
    /// </summary>
    public string SupplierNameL { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编号(左)
    /// </summary>
    public string? SupplierNumberL { get; set; }

    /// <summary>
    /// 仓库编码(左)
    /// </summary>
    public string WarehouseCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称(左)
    /// </summary>
    public string WarehouseNameL { get; set; } = string.Empty;

    /// <summary>
    /// 度数类型(左)
    /// </summary>
    public string? DegreesTypeL { get; set; }

    /// <summary>
    /// 球镜(左)
    /// </summary>
    public int SPHL { get; set; }

    /// <summary>
    /// 球镜折算度数(左)
    /// </summary>
    public decimal SPHLDecimal { get; set; }

    /// <summary>
    /// 柱镜(左)
    /// </summary>
    public int CYLL { get; set; }

    /// <summary>
    /// 柱镜折算度数(左)
    /// </summary>
    public decimal CYLLDecimal { get; set; }

    /// <summary>
    /// 下加光(左)
    /// </summary>
    public int ADDL { get; set; }

    /// <summary>
    /// 下加光折算度数(左)
    /// </summary>
    public decimal ADDLDecimal { get; set; }

    /// <summary>
    /// 直径(左)
    /// </summary>
    public int DiameterL { get; set; }

    /// <summary>
    /// 轴位(左)
    /// </summary>
    public int AXISL { get; set; }

    /// <summary>
    /// 瞳距(左)
    /// </summary>
    public double PDL { get; set; }

    /// <summary>
    /// 瞳高(左)
    /// </summary>
    public double PHL { get; set; }

    /// <summary>
    /// 基弧(左)
    /// </summary>
    public string? BaseL { get; set; }

    /// <summary>
    /// 中心厚度(左)
    /// </summary>
    public double CenterThicknessL { get; set; }

    /// <summary>
    /// 刀边(左)
    /// </summary>
    public bool KnifeSideL { get; set; }

    /// <summary>
    /// 移中心(左)
    /// </summary>
    public string? DecenterL { get; set; }

    /// <summary>
    /// 棱镜(左)
    /// </summary>
    public string? PrismL { get; set; }

    /// <summary>
    /// 镜架(左)
    /// </summary>
    public string? ShelfL { get; set; }

    /// <summary>
    /// 数量(左)
    /// </summary>
    public int QtyL { get; set; }

    /// <summary>
    /// 镀膜
    /// </summary>
    public string? Coating { get; set; }

    /// <summary>
    /// 染色颜色
    /// </summary>
    public string? TintingColor { get; set; }

    /// <summary>
    /// 水银
    /// </summary>
    public string? Mirror { get; set; }

    /// <summary>
    /// 染色代号
    /// </summary>
    public string? TintingCode { get; set; }

    /// <summary>
    /// 染色名称
    /// </summary>
    public string? TintingName { get; set; }

    /// <summary>
    /// UV
    /// </summary>
    public bool UV { get; set; }

    /// <summary>
    /// 抛光
    /// </summary>
    public bool PaoGuang { get; set; }

    /// <summary>
    /// 彩边
    /// </summary>
    public string? CaiBian { get; set; }

    /// <summary>
    /// 加硬
    /// </summary>
    public bool Hard { get; set; }

    /// <summary>
    /// 车边
    /// </summary>
    public string? CheBian { get; set; }

    /// <summary>
    /// 开坑
    /// </summary>
    public string? KaiKeng { get; set; }

    /// <summary>
    /// 批花
    /// </summary>
    public string? PiHua { get; set; }

    /// <summary>
    /// 钻孔
    /// </summary>
    public string? ZuanKong { get; set; }

    /// <summary>
    /// 镜架
    /// </summary>
    public string? Frame { get; set; }

    /// <summary>
    /// 抛光说明
    /// </summary>
    public string? Polish { get; set; }

    /// <summary>
    /// Auro
    /// </summary>
    public string? Auro { get; set; }

    /// <summary>
    /// 边型
    /// </summary>
    public string? Edge { get; set; }

    /// <summary>
    /// 超级开坑
    /// </summary>
    public string? Super { get; set; }

    /// <summary>
    /// 特别要求
    /// </summary>
    public string? Special { get; set; }

    /// <summary>
    /// 特别要求代号
    /// </summary>
    public string? SpecialCode { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string? CreatedByName { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// 跟单条码数字
    /// </summary>
    public string? DocumentaryBarCodeNumber { get; set; }

    /// <summary>
    /// 右眼镭射标记
    /// </summary>
    public byte[]? MarkingAttachmentR { get; set; }

    /// <summary>
    /// 左眼镭射标记
    /// </summary>
    public byte[]? MarkingAttachmentL { get; set; }

}
