using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单分页查询
/// </summary>
public sealed class GetPageLeaveWarehouseOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<LeaveWarehouseOrderDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 类型(可空)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 出仓单号(可空)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 客户组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 出库批次号(可空)
    /// </summary>
    public string? LeaveStockBatchNumber { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 关联客户单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 关联客户PO号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 创建人(可空)
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建时间起(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建时间止(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 是否打印(可空)
    /// </summary>
    public bool? IsPrinted { get; set; }
}

/// <summary>
/// 出仓单分页查询处理器
/// </summary>
[TransientService]
public sealed class GetPageLeaveWarehouseOrdersQueryHandler : IQueryHandler<GetPageLeaveWarehouseOrdersQuery, PagedResultDto<LeaveWarehouseOrderDto>>
{
    private readonly ILeaveWarehouseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    public GetPageLeaveWarehouseOrdersQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public Task<PagedResultDto<LeaveWarehouseOrderDto>> HandleAsync(GetPageLeaveWarehouseOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
