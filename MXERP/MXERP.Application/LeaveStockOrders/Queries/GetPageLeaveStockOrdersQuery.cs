using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 分页获取出库单列表(对应 Java GetPageLeaveStockOrdersQuery)
/// </summary>
public sealed class GetPageLeaveStockOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<LeaveStockOrderDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 出库单号(可空)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 业务类型(可空)
    /// </summary>
    public string? BusinessType { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 创建人(可空)
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建开始时间(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 完成开始时间(可空)
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 完成结束时间(可空)
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 状态(可空; 不传时默认排除 Canceled)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页获取出库单列表处理器
/// </summary>
[TransientService]
public sealed class GetPageLeaveStockOrdersQueryHandler : IQueryHandler<GetPageLeaveStockOrdersQuery, PagedResultDto<LeaveStockOrderDto>>
{
    private readonly ILeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    public GetPageLeaveStockOrdersQueryHandler(ILeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<LeaveStockOrderDto>> HandleAsync(GetPageLeaveStockOrdersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
