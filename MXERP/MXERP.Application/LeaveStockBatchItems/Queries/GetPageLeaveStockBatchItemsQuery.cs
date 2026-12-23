using MXERP.Application.LeaveStockBatches.Queries;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatchItems.Queries;

/// <summary>
/// 分页查询出库批次项
/// </summary>
public sealed class GetPageLeaveStockBatchItemsQuery
    : PagedResultRequestDto,
        IQuery<PagedResultDto<LeaveStockBatchItemExpandedDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 采购批次号
    /// </summary>
    public string? PurchaseBatchNumber { get; set; }

    /// <summary>
    /// 关联类型
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联Id
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 关联项Id
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联号
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 业务单客户单号
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 业务单客户PO号
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 业务单公司订单编号
    /// </summary>
    public string? RelationOrderRef { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 客人产品代码
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 未录入的工序Id
    /// </summary>
    public long? NoInputWorkStepId { get; set; }

    /// <summary>
    /// 已录入的工序Id
    /// </summary>
    public long? InputWorkStepId { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建开始时间
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 完成开始时间
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 完成结束时间
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 是否打印
    /// </summary>
    public bool? IsPrinted { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 是否只查询可开单(出库数量 - 开单数量 > 0)
    /// </summary>
    public bool? OnlyBillable { get; set; }

    /// <summary>
    /// 排除的Key列表
    /// </summary>
    public List<string> NotInKeys { get; set; } = [];
}

/// <summary>
/// 分页查询出库批次项处理器
/// </summary>
[TransientService]
public sealed class GetPageLeaveStockBatchItemsQueryHandler
    : IQueryHandler<
        GetPageLeaveStockBatchItemsQuery,
        PagedResultDto<LeaveStockBatchItemExpandedDto>
    >
{
    private readonly ILeaveStockBatchItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次项查询服务</param>
    public GetPageLeaveStockBatchItemsQueryHandler(ILeaveStockBatchItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<LeaveStockBatchItemExpandedDto>> HandleAsync(
        GetPageLeaveStockBatchItemsQuery query,
        CancellationToken cancellationToken
    )
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
