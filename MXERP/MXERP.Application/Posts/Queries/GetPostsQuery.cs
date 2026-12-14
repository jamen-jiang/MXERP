using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 查询所有岗位列表(对应 Java 的 GetPostsQuery)
/// </summary>
public sealed class GetPostsQuery : IQuery<List<PostDto>>
{
}

/// <summary>
/// 查询所有岗位列表处理器
/// </summary>
[TransientService]
public sealed class GetPostsQueryHandler : IQueryHandler<GetPostsQuery, List<PostDto>>
{
    private readonly IPostQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">岗位查询服务</param>
    public GetPostsQueryHandler(IPostQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PostDto>> HandleAsync(GetPostsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
