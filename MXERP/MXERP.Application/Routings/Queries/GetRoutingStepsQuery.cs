using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 按路线Id查询工序行列表(供其它上下文嵌套查询用)
/// </summary>
public sealed class GetRoutingStepsQuery : IQuery<List<RoutingStepDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetRoutingStepsQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="routingId">路线Id</param>
    public GetRoutingStepsQuery(long routingId)
    {
        RoutingId = routingId;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long RoutingId { get; set; }
}

/// <summary>
/// 按路线Id查询工序行列表查询处理器
/// </summary>
[TransientService]
public sealed class GetRoutingStepsQueryHandler : IQueryHandler<GetRoutingStepsQuery, List<RoutingStepDto>>
{
    private readonly IRoutingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">路线查询服务</param>
    public GetRoutingStepsQueryHandler(IRoutingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<RoutingStepDto>> HandleAsync(GetRoutingStepsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetStepsByRoutingIdAsync(query.RoutingId, cancellationToken);
    }
}
