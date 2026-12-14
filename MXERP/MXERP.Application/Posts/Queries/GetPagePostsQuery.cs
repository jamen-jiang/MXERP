using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 分页查询岗位列表(对应 Java 的 GetPagePostsQuery)
/// </summary>
public sealed class GetPagePostsQuery : PagedResultRequestDto, IQuery<PagedResultDto<PostDto>>
{
    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 岗位名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long? RankId { get; set; }
}

/// <summary>
/// 分页查询岗位列表处理器
/// </summary>
[TransientService]
public sealed class GetPagePostsQueryHandler : IQueryHandler<GetPagePostsQuery, PagedResultDto<PostDto>>
{
    private readonly IPostQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">岗位查询服务</param>
    public GetPagePostsQueryHandler(IPostQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PostDto>> HandleAsync(GetPagePostsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
