using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 按Id查询应用(对应 Java 的 GetAppByIdQuery)
/// </summary>
public sealed class GetAppByIdQuery : IQuery<AppDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">应用Id</param>
    public GetAppByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 应用Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 按Id查询应用处理器
/// </summary>
[TransientService]
public sealed class GetAppByIdQueryHandler : IQueryHandler<GetAppByIdQuery, AppDto>
{
    private readonly IAppQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">应用查询服务</param>
    public GetAppByIdQueryHandler(IAppQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<AppDto> HandleAsync(GetAppByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("应用不存在!");
    }
}
