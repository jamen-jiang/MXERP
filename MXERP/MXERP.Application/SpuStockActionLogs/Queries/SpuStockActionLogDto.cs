using Snow.Application.Dtos;

namespace MXERP.Application.SpuStockActionLogs.Queries;

/// <summary>
/// 产品出入库记录
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuStockActionLogResponse。与出入库记录的区别: 没有 Sku 维度,
/// 数量按产品+仓库汇总, 因此不带 SkuId / SpecAttributes / DegreesType。
/// </remarks>
public sealed class SpuStockActionLogDto : EntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据类型
    /// </summary>
    public string StockActionOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据Id
    /// </summary>
    public long StockActionOrderId { get; set; }

    /// <summary>
    /// 出入库单据编号
    /// </summary>
    public string StockActionOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店编码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 客户组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组编码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述(可空)
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id(可空)
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 供应商编码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 仓库编码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string WarehouseName { get; set; } = string.Empty;

    /// <summary>
    /// 数量(可空)
    /// </summary>
    public double? Qty { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 完成人Id(可空)
    /// </summary>
    public long? FinisherId { get; set; }

    /// <summary>
    /// 完成人名称(可空)
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }

    /// <summary>
    /// 产品属性(可空)
    /// </summary>
    public SortedDictionary<string, object?>? SpuAttributes { get; set; }
}
