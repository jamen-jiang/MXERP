using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Positions.Queries;

/// <summary>
/// 查询所有仓位列表(对应 Java 的 GetPositionsQuery)
/// </summary>
public sealed class GetPositionsQuery : IQuery<List<PositionDto>>
{
}

/// <summary>
/// 查询所有仓位列表处理器
/// </summary>
[TransientService]
public sealed class GetPositionsQueryHandler : IQueryHandler<GetPositionsQuery, List<PositionDto>>
{
    private readonly IPositionQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓位查询服务</param>
    public GetPositionsQueryHandler(IPositionQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PositionDto>> HandleAsync(GetPositionsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
