using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Ranks.Queries;

/// <summary>
/// 查询所有职级列表(对应 Java 的 GetRanksQuery)
/// </summary>
public sealed class GetRanksQuery : IQuery<List<RankDto>>
{
}

/// <summary>
/// 查询所有职级列表处理器
/// </summary>
[TransientService]
public sealed class GetRanksQueryHandler : IQueryHandler<GetRanksQuery, List<RankDto>>
{
    private readonly IRankQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">职级查询服务</param>
    public GetRanksQueryHandler(IRankQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<RankDto>> HandleAsync(GetRanksQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
