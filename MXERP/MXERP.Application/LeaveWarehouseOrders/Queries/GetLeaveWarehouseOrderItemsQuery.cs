using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 获取出仓单项列表查询
/// </summary>
public sealed class GetLeaveWarehouseOrderItemsQuery : IQuery<List<LeaveWarehouseOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    public GetLeaveWarehouseOrderItemsQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 获取出仓单项列表查询处理器
/// </summary>
[TransientService]
public sealed class GetLeaveWarehouseOrderItemsQueryHandler : IQueryHandler<GetLeaveWarehouseOrderItemsQuery, List<LeaveWarehouseOrderItemDto>>
{
    private readonly ILeaveWarehouseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    public GetLeaveWarehouseOrderItemsQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理获取出仓单项列表查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单项列表</returns>
    public Task<List<LeaveWarehouseOrderItemDto>> HandleAsync(GetLeaveWarehouseOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
