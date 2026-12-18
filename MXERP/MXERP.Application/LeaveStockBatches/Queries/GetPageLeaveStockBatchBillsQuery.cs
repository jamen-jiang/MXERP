using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 分页查询出库批次可开单列表
/// </summary>
public sealed class GetPageLeaveStockBatchBillsQuery : PagedResultRequestDto, IQuery<PagedResultDto<LeaveStockBatchBillDto>>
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
    /// 关联类型
    /// </summary>
    public string? RelationType { get; set; }
    /// <summary>
    /// 关联Id
    /// </summary>
    public long? RelationId { get; set; }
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
    /// 业务类型
    /// </summary>
    public string? BusinessType { get; set; }
    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }
    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }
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
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }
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
    /// 排除的Key列表
    /// </summary>
    public List<string> NotInKeys { get; set; } = [];
}

/// <summary>
/// 分页查询出库批次可开单列表处理器
/// </summary>
[TransientService]
public sealed class GetPageLeaveStockBatchBillsQueryHandler : IQueryHandler<GetPageLeaveStockBatchBillsQuery, PagedResultDto<LeaveStockBatchBillDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetPageLeaveStockBatchBillsQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<LeaveStockBatchBillDto>> HandleAsync(GetPageLeaveStockBatchBillsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageBillsAsync(query, cancellationToken);
    }
}
