using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.OrderEvents.Queries;

/// <summary>
/// 分页查询订单事件: 对应 Java 侧 GetPageOrderEventsQuery(空体, 无过滤条件)
/// </summary>
public sealed class GetPageOrderEventsQuery : PagedResultRequestDto, IQuery<PagedResultDto<OrderEventDto>>
{
}

/// <summary>
/// 分页查询订单事件处理器
/// </summary>
[TransientService]
public sealed class GetPageOrderEventsQueryHandler : IQueryHandler<GetPageOrderEventsQuery, PagedResultDto<OrderEventDto>>
{
    private readonly IOrderEventQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">订单事件查询服务</param>
    public GetPageOrderEventsQueryHandler(IOrderEventQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<OrderEventDto>> HandleAsync(GetPageOrderEventsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
