using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 获取出仓单详情查询
/// </summary>
public sealed class GetLeaveWarehouseOrderQuery : IQuery<LeaveWarehouseOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出仓单Id</param>
    public GetLeaveWarehouseOrderQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出仓单Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 获取出仓单详情查询处理器
/// </summary>
[TransientService]
public sealed class GetLeaveWarehouseOrderQueryHandler : IQueryHandler<GetLeaveWarehouseOrderQuery, LeaveWarehouseOrderDto>
{
    private readonly ILeaveWarehouseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    public GetLeaveWarehouseOrderQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理获取详情查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单</returns>
    public async Task<LeaveWarehouseOrderDto> HandleAsync(GetLeaveWarehouseOrderQuery query, CancellationToken cancellationToken = default)
    {
        LeaveWarehouseOrderDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException($"出仓单:{query.Id}不存在!");
        }
        return dto;
    }
}
