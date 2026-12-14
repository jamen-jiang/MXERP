using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 按Id查询工序(对应 Java GetProcessByIdQuery)
/// </summary>
public sealed class GetProcessByIdQuery : IQuery<ProcessDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工序Id</param>
    public GetProcessByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 工序Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询工序处理器
/// </summary>
[TransientService]
public sealed class GetProcessByIdQueryHandler : IQueryHandler<GetProcessByIdQuery, ProcessDto>
{
    private readonly IProcessQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工序查询服务</param>
    public GetProcessByIdQueryHandler(IProcessQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<ProcessDto> HandleAsync(GetProcessByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("工序不存在!");
    }
}
