using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrderItems.Queries;

/// <summary>
/// 分页获取出仓单项列表
/// </summary>
public sealed class GetPageLeaveWarehouseOrderItemsQuery : PagedResultRequestDto, IQuery<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>>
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
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 业务单客户单号(可空)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 业务单客户PO号(可空)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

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
    /// 是否打印(可空)
    /// </summary>
    public bool? IsPrinted { get; set; }
}

/// <summary>
/// 分页获取出仓单项列表处理器
/// </summary>
[TransientService]
public sealed class GetPageLeaveWarehouseOrderItemsQueryHandler : IQueryHandler<GetPageLeaveWarehouseOrderItemsQuery, PagedResultDto<LeaveWarehouseOrderItemExpandedDto>>
{
    private readonly ILeaveWarehouseOrderItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单项查询服务</param>
    public GetPageLeaveWarehouseOrderItemsQueryHandler(ILeaveWarehouseOrderItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> HandleAsync(GetPageLeaveWarehouseOrderItemsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
