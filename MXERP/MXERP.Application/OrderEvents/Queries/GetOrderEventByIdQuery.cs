using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.OrderEvents.Queries;

/// <summary>
/// 按Id查询订单事件: 对应 Java 侧 GetOrderEventByIdQuery
/// </summary>
public sealed class GetOrderEventByIdQuery : IQuery<OrderEventDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetOrderEventByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">订单事件Id</param>
    public GetOrderEventByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 订单事件Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询订单事件处理器: 不存在时抛「订单事件不存在!」
/// </summary>
[TransientService]
public sealed class GetOrderEventByIdQueryHandler : IQueryHandler<GetOrderEventByIdQuery, OrderEventDto>
{
    private readonly IOrderEventQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">订单事件查询服务</param>
    public GetOrderEventByIdQueryHandler(IOrderEventQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<OrderEventDto> HandleAsync(GetOrderEventByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        OrderEventDto? response = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (response is null)
        {
            throw new UserFriendlyException("订单事件不存在!");
        }

        return response;
    }
}
