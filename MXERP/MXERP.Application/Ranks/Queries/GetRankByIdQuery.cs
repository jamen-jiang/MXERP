using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Ranks.Queries;

/// <summary>
/// 按Id查询职级(对应 Java 的 GetRankByIdQuery)
/// </summary>
public sealed class GetRankByIdQuery : IQuery<RankDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">职级Id</param>
    public GetRankByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询职级处理器
/// </summary>
[TransientService]
public sealed class GetRankByIdQueryHandler : IQueryHandler<GetRankByIdQuery, RankDto>
{
    private readonly IRankQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">职级查询服务</param>
    public GetRankByIdQueryHandler(IRankQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<RankDto> HandleAsync(GetRankByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("职级不存在!");
    }
}
