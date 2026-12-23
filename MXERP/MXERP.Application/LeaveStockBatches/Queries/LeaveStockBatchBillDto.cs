using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次可开单
/// </summary>
public sealed class LeaveStockBatchBillDto : AuditedEntityDto
{
    /// <summary>
    /// 分组键
    /// </summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
    /// <summary>
    /// 出库批次号
    /// </summary>
    public string Number { get; set; } = string.Empty;
    /// <summary>
    /// 关联类型
    /// </summary>
    public string RelationType { get; set; } = string.Empty;
    /// <summary>
    /// 关联Id
    /// </summary>
    public long RelationId { get; set; }
    /// <summary>
    /// 关联号
    /// </summary>
    public string RelationNumber { get; set; } = string.Empty;
    /// <summary>
    /// 业务单客户单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }
    /// <summary>
    /// 业务单客户PO号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }
    /// <summary>
    /// 业务单公司订单编号(可空)
    /// </summary>
    public string? RelationOrderRef { get; set; }
    /// <summary>
    /// 部门Id(可空)
    /// </summary>
    public long? DepartmentId { get; set; }
    /// <summary>
    /// 部门代码(可空)
    /// </summary>
    public string? DepartmentCode { get; set; }
    /// <summary>
    /// 部门名称(可空)
    /// </summary>
    public string? DepartmentName { get; set; }
    /// <summary>
    /// 公司Id(可空)
    /// </summary>
    public long? CompanyId { get; set; }
    /// <summary>
    /// 公司代码(可空)
    /// </summary>
    public string? CompanyCode { get; set; }
    /// <summary>
    /// 公司名称(可空)
    /// </summary>
    public string? CompanyName { get; set; }
    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }
    /// <summary>
    /// 门店代码(可空)
    /// </summary>
    public string? StoreCode { get; set; }
    /// <summary>
    /// 门店名称(可空)
    /// </summary>
    public string? StoreName { get; set; }
    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }
    /// <summary>
    /// 客户组代码(可空)
    /// </summary>
    public string? CustomerGroupCode { get; set; }
    /// <summary>
    /// 客户组名称(可空)
    /// </summary>
    public string? CustomerGroupName { get; set; }
    /// <summary>
    /// 销售产品Id(可空)
    /// </summary>
    public long? SalesSpuId { get; set; }
    /// <summary>
    /// 销售产品代码(可空)
    /// </summary>
    public string? SalesSpuCode { get; set; }
    /// <summary>
    /// 销售产品名称(可空)
    /// </summary>
    public string? SalesSpuName { get; set; }
    /// <summary>
    /// 客人产品Id(可空)
    /// </summary>
    public long? CustomerSpuId { get; set; }
    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }
    /// <summary>
    /// 客人产品镜袋编号(可空)
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }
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
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }
    /// <summary>
    /// 仓库代码(可空)
    /// </summary>
    public string? WarehouseCode { get; set; }
    /// <summary>
    /// 仓库名称(可空)
    /// </summary>
    public string? WarehouseName { get; set; }
    /// <summary>
    /// 可开单数量
    /// </summary>
    public double Qty { get; set; }
}
