using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockPlans.Queries;

/// <summary>
/// 出库计划响应
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockPlanResponse。
/// Java 里中间那段 salesSpu/customerSpu/skuItems 字段是注释掉的, 这里不迁。
/// </remarks>
public sealed class LeaveStockPlanDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 关联类型
    /// </summary>
    public string RelationType { get; set; } = string.Empty;

    /// <summary>
    /// 关联Id
    /// </summary>
    public long RelationId { get; set; }

    /// <summary>
    /// 关联项Id
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联单号
    /// </summary>
    public string RelationNumber { get; set; } = string.Empty;

    /// <summary>
    /// 关联客户订单号
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 关联客户PO号
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 关联订单参考号
    /// </summary>
    public string? RelationOrderRef { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 部门代码
    /// </summary>
    public string? DepartmentCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string? CompanyCode { get; set; }

    /// <summary>
    /// 公司名称
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string? StoreCode { get; set; }

    /// <summary>
    /// 门店名称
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
    /// 数量
    /// </summary>
    public double Qty { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 出库计划项
    /// </summary>
    public List<LeaveStockPlanItemDto> SkuInfos { get; set; } = [];
}
