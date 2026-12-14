using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Jobs.Queries;

/// <summary>
/// 按Id查询定时任务(对应 Java GetJobByIdQuery)
/// </summary>
public sealed class GetJobByIdQuery : IQuery<JobDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetJobByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">任务Id</param>
    public GetJobByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 任务Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询定时任务处理器(对应 Java GetJobByIdQueryHandler)
/// </summary>
[TransientService]
public sealed class GetJobByIdQueryHandler : IQueryHandler<GetJobByIdQuery, JobDto>
{
    private readonly IJobQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">定时任务查询服务</param>
    public GetJobByIdQueryHandler(IJobQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<JobDto> HandleAsync(GetJobByIdQuery query, CancellationToken cancellationToken)
    {
        JobDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("任务不存在!");
        }

        return dto;
    }
}
