using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 按Id查询工艺路线
/// </summary>
public sealed class GetRoutingQuery : IQuery<RoutingDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetRoutingQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">路线Id</param>
    public GetRoutingQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询工艺路线查询处理器
/// </summary>
[TransientService]
public sealed class GetRoutingQueryHandler : IQueryHandler<GetRoutingQuery, RoutingDto>
{
    private readonly IRoutingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">路线查询服务</param>
    public GetRoutingQueryHandler(IRoutingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<RoutingDto> HandleAsync(GetRoutingQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        RoutingDto? response = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (response is null)
        {
            throw new UserFriendlyException("路线不存在!");
        }

        return response;
    }
}
