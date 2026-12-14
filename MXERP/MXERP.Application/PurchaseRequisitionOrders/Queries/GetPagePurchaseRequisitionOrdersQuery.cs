using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 分页查询申购单
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPagePurchaseRequisitionOrdersQuery; 流水号解析字段由查询服务内部完成, 不对外暴露。
/// </remarks>
public sealed class GetPagePurchaseRequisitionOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<PurchaseRequisitionOrderDto>>
{
    /// <summary>
    /// 单号（可空）
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 流水号（可空）
    /// </summary>
    public string? SerialNumber { get; set; }

    /// <summary>
    /// 部门Id（可空）
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 公司Id（可空）
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 产品Id（可空）
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 创建人名称（可空）
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建时间起（可空）
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建时间止（可空）
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 状态（可空, 不传时排除已取消）
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页查询申购单处理器
/// </summary>
[TransientService]
public sealed class GetPagePurchaseRequisitionOrdersQueryHandler
    : IQueryHandler<GetPagePurchaseRequisitionOrdersQuery, PagedResultDto<PurchaseRequisitionOrderDto>>
{
    private readonly IPurchaseRequisitionOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">申购单查询服务</param>
    public GetPagePurchaseRequisitionOrdersQueryHandler(IPurchaseRequisitionOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PurchaseRequisitionOrderDto>> HandleAsync(
        GetPagePurchaseRequisitionOrdersQuery query,
        CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
