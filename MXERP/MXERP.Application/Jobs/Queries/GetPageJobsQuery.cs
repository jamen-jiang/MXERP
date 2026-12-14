using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Queries;

/// <summary>
/// 分页查询定时任务(对应 Java GetPageJobsQuery)
/// </summary>
public sealed class GetPageJobsQuery : PagedResultRequestDto, IQuery<PagedResultDto<JobDto>>
{
    /// <summary>
    /// 名称: 模糊匹配
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询定时任务处理器(对应 Java GetPageJobsQueryHandler)
/// </summary>
[TransientService]
public sealed class GetPageJobsQueryHandler : IQueryHandler<GetPageJobsQuery, PagedResultDto<JobDto>>
{
    private readonly IJobQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">定时任务查询服务</param>
    public GetPageJobsQueryHandler(IJobQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<JobDto>> HandleAsync(GetPageJobsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
