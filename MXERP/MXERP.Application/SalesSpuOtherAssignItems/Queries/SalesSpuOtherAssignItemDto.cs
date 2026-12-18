using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 销售产品其他分配项响应
/// </summary>
public sealed class SalesSpuOtherAssignItemDto : AuditedEntityDto
{
    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string SalesSpuName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述(可空)
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    public string Coating { get; set; } = string.Empty;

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
    /// 产品描述(可空)
    /// </summary>
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>
    /// 供应商数字代码(可空)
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
}
