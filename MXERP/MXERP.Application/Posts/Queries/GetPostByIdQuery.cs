using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 按Id查询岗位(对应 Java 的 GetPostByIdQuery)
/// </summary>
public sealed class GetPostByIdQuery : IQuery<PostDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">岗位Id</param>
    public GetPostByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 岗位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询岗位处理器
/// </summary>
[TransientService]
public sealed class GetPostByIdQueryHandler : IQueryHandler<GetPostByIdQuery, PostDto>
{
    private readonly IPostQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">岗位查询服务</param>
    public GetPostByIdQueryHandler(IPostQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PostDto> HandleAsync(GetPostByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("岗位不存在!");
    }
}
