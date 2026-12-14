using MXERP.Application.Processes.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 查询所有工序列表(对应 Java GetProcessesQuery)
/// </summary>
public sealed class GetProcessesQuery : IQuery<List<ProcessDto>>
{
}

/// <summary>
/// 查询所有工序列表处理器
/// </summary>
[TransientService]
public sealed class GetProcessesQueryHandler : IQueryHandler<GetProcessesQuery, List<ProcessDto>>
{
    private readonly IProcessQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工序查询服务</param>
    public GetProcessesQueryHandler(IProcessQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<ProcessDto>> HandleAsync(GetProcessesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
