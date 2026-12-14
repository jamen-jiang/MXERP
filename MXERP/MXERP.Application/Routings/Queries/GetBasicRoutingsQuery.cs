using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 查询所有工艺路线列表(下拉框用)
/// </summary>
public sealed class GetBasicRoutingsQuery : IQuery<List<RoutingDto>>
{
}

/// <summary>
/// 查询所有工艺路线列表查询处理器(下拉框用)
/// </summary>
[TransientService]
public sealed class GetBasicRoutingsQueryHandler : IQueryHandler<GetBasicRoutingsQuery, List<RoutingDto>>
{
    private readonly IRoutingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">路线查询服务</param>
    public GetBasicRoutingsQueryHandler(IRoutingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<RoutingDto>> HandleAsync(GetBasicRoutingsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
