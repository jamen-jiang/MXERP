namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品分配项响应(对应 Java SalesSpuAssignItemResponse)
/// </summary>
public sealed class SalesSpuAssignItemDto
{
    /// <summary>
    /// 分配项Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 序列
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// 供应商编号
    /// </summary>
    public string? SupplierNumber { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string WarehouseName { get; set; } = string.Empty;

    /// <summary>
    /// 是否优先订购
    /// </summary>
    public bool IsPriorityCustomized { get; set; }
}
