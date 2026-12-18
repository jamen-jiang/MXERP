using Snow.Application.Dtos;

namespace MXERP.Application.TripleInvoices.Queries;

/// <summary>
/// 三联发票
/// </summary>
/// <remarks>
/// 对应 Java 侧 TripleInvoiceResponse。R/L 两侧字段各一套, 命名沿用领域实体的后缀写法(如 Sphr / Cylr)。
/// 派生属性 SphRDecimal 等对应 Java 的 getSphRDecimal(): 以分为单位存储, 展示时左移两位。
/// </remarks>
public sealed class TripleInvoiceDto : EntityDto
{
    /// <summary>
    /// 发票号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 客户发票抬头编号
    /// </summary>
    public string CustomerInvoiceTitleNumber { get; set; } = string.Empty;

    /// <summary>
    /// 开单时间
    /// </summary>
    public DateTime CreationTime { get; set; }

    /// <summary>
    /// 零售单Id
    /// </summary>
    public long RetailOrderId { get; set; }

    /// <summary>
    /// 零售单号
    /// </summary>
    public string RetailOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 零售单客户订单号
    /// </summary>
    public string RetailOrderCustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 零售单客户PO号(可空)
    /// </summary>
    public string? RetailOrderCustomerPONumber { get; set; }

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
    /// 门店编号
    /// </summary>
    public string StoreNumber { get; set; } = string.Empty;

    /// <summary>
    /// 门店发票抬头
    /// </summary>
    public string StoreInvoiceTitle { get; set; } = string.Empty;

    /// <summary>
    /// 门店地址(可空)
    /// </summary>
    public string? StoreAddress { get; set; }

    /// <summary>
    /// 门店电话(可空)
    /// </summary>
    public string? StoreTelephone { get; set; }

    /// <summary>
    /// 右眼销售产品Id
    /// </summary>
    public long SalesSpuIdR { get; set; }

    /// <summary>
    /// 右眼销售产品代码
    /// </summary>
    public string SalesSpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼销售产品名称
    /// </summary>
    public string SalesSpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescriptionR { get; set; }

    /// <summary>
    /// 右眼销售产品包装信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfoR { get; set; }

    /// <summary>
    /// 右眼客户产品Id(可空)
    /// </summary>
    public long? CustomerSpuIdR { get; set; }

    /// <summary>
    /// 右眼客户产品代码(可空)
    /// </summary>
    public string? CustomerSpuCodeR { get; set; }

    /// <summary>
    /// 右眼客户产品袋号(可空)
    /// </summary>
    public string? CustomerSpuBagNumberR { get; set; }

    /// <summary>
    /// 右眼品牌Id(可空)
    /// </summary>
    public long? BrandIdR { get; set; }

    /// <summary>
    /// 右眼品牌代码(可空)
    /// </summary>
    public string? BrandCodeR { get; set; }

    /// <summary>
    /// 右眼品牌名称(可空)
    /// </summary>
    public string? BrandNameR { get; set; }

    /// <summary>
    /// 右眼产品Id
    /// </summary>
    public long SpuIdR { get; set; }

    /// <summary>
    /// 右眼产品代码
    /// </summary>
    public string SpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼产品名称
    /// </summary>
    public string SpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼供应商Id(可空)
    /// </summary>
    public long? SupplierIdR { get; set; }

    /// <summary>
    /// 右眼供应商代码(可空)
    /// </summary>
    public string? SupplierCodeR { get; set; }

    /// <summary>
    /// 右眼仓库Id
    /// </summary>
    public long WarehouseIdR { get; set; }

    /// <summary>
    /// 右眼仓库代码
    /// </summary>
    public string WarehouseCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼球镜类型
    /// </summary>
    public string DegreesTypeR { get; set; } = string.Empty;

    /// <summary>
    /// 右眼球镜(以分为单位)
    /// </summary>
    public int Sphr { get; set; }

    /// <summary>
    /// 右眼柱镜(以分为单位)
    /// </summary>
    public int Cylr { get; set; }

    /// <summary>
    /// 右眼下加光(以分为单位, 可空)
    /// </summary>
    public int? Addr { get; set; }

    /// <summary>
    /// 右眼直径(可空)
    /// </summary>
    public int? DiameterR { get; set; }

    /// <summary>
    /// 右眼轴位(可空)
    /// </summary>
    public int? Axisr { get; set; }

    /// <summary>
    /// 右眼瞳距(可空)
    /// </summary>
    public double? Pdr { get; set; }

    /// <summary>
    /// 右眼瞳高(可空)
    /// </summary>
    public double? Phr { get; set; }

    /// <summary>
    /// 右眼基弧(可空)
    /// </summary>
    public string? BaseR { get; set; }

    /// <summary>
    /// 右眼中心厚度(可空)
    /// </summary>
    public double? CenterThicknessR { get; set; }

    /// <summary>
    /// 右眼刀边(可空)
    /// </summary>
    public bool? KnifeSideR { get; set; }

    /// <summary>
    /// 右眼偏心(可空)
    /// </summary>
    public string? DecenterR { get; set; }

    /// <summary>
    /// 右眼棱镜(可空)
    /// </summary>
    public string? PrismR { get; set; }

    /// <summary>
    /// 右眼数量
    /// </summary>
    public double QtyR { get; set; }

    /// <summary>
    /// 左眼销售产品Id
    /// </summary>
    public long SalesSpuIdL { get; set; }

    /// <summary>
    /// 左眼销售产品代码
    /// </summary>
    public string SalesSpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼销售产品名称
    /// </summary>
    public string SalesSpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescriptionL { get; set; }

    /// <summary>
    /// 左眼销售产品包装信息(可空)
    /// </summary>
    public string? SalesSpuPacketInfoL { get; set; }

    /// <summary>
    /// 左眼客户产品Id(可空)
    /// </summary>
    public long? CustomerSpuIdL { get; set; }

    /// <summary>
    /// 左眼客户产品代码(可空)
    /// </summary>
    public string? CustomerSpuCodeL { get; set; }

    /// <summary>
    /// 左眼客户产品袋号(可空)
    /// </summary>
    public string? CustomerSpuBagNumberL { get; set; }

    /// <summary>
    /// 左眼品牌Id(可空)
    /// </summary>
    public long? BrandIdL { get; set; }

    /// <summary>
    /// 左眼品牌代码(可空)
    /// </summary>
    public string? BrandCodeL { get; set; }

    /// <summary>
    /// 左眼品牌名称(可空)
    /// </summary>
    public string? BrandNameL { get; set; }

    /// <summary>
    /// 左眼产品Id
    /// </summary>
    public long SpuIdL { get; set; }

    /// <summary>
    /// 左眼产品代码
    /// </summary>
    public string SpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼产品名称
    /// </summary>
    public string SpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼供应商Id(可空)
    /// </summary>
    public long? SupplierIdL { get; set; }

    /// <summary>
    /// 左眼供应商代码(可空)
    /// </summary>
    public string? SupplierCodeL { get; set; }

    /// <summary>
    /// 左眼仓库Id
    /// </summary>
    public long WarehouseIdL { get; set; }

    /// <summary>
    /// 左眼仓库代码
    /// </summary>
    public string WarehouseCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼球镜类型
    /// </summary>
    public string DegreesTypeL { get; set; } = string.Empty;

    /// <summary>
    /// 左眼球镜(以分为单位)
    /// </summary>
    public int Sphl { get; set; }

    /// <summary>
    /// 左眼柱镜(以分为单位)
    /// </summary>
    public int Cyll { get; set; }

    /// <summary>
    /// 左眼下加光(以分为单位, 可空)
    /// </summary>
    public int? Addl { get; set; }

    /// <summary>
    /// 左眼直径(可空)
    /// </summary>
    public int? DiameterL { get; set; }

    /// <summary>
    /// 左眼轴位(可空)
    /// </summary>
    public int? Axisl { get; set; }

    /// <summary>
    /// 左眼瞳距(可空)
    /// </summary>
    public double? Pdl { get; set; }

    /// <summary>
    /// 左眼瞳高(可空)
    /// </summary>
    public double? Phl { get; set; }

    /// <summary>
    /// 左眼基弧(可空)
    /// </summary>
    public string? BaseL { get; set; }

    /// <summary>
    /// 左眼中心厚度(可空)
    /// </summary>
    public double? CenterThicknessL { get; set; }

    /// <summary>
    /// 左眼刀边(可空)
    /// </summary>
    public bool? KnifeSideL { get; set; }

    /// <summary>
    /// 左眼偏心(可空)
    /// </summary>
    public string? DecenterL { get; set; }

    /// <summary>
    /// 左眼棱镜(可空)
    /// </summary>
    public string? PrismL { get; set; }

    /// <summary>
    /// 左眼数量
    /// </summary>
    public double QtyL { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 右眼球镜(元)
    /// </summary>
    public decimal SphRDecimal => Sphr / 100m;

    /// <summary>
    /// 右眼柱镜(元)
    /// </summary>
    public decimal CylRDecimal => Cylr / 100m;

    /// <summary>
    /// 右眼下加光(元, 可空)
    /// </summary>
    public decimal? AddRDecimal => Addr.HasValue ? Addr.Value / 100m : null;

    /// <summary>
    /// 左眼球镜(元)
    /// </summary>
    public decimal SphLDecimal => Sphl / 100m;

    /// <summary>
    /// 左眼柱镜(元)
    /// </summary>
    public decimal CylLDecimal => Cyll / 100m;

    /// <summary>
    /// 左眼下加光(元, 可空)
    /// </summary>
    public decimal? AddLDecimal => Addl.HasValue ? Addl.Value / 100m : null;
}
