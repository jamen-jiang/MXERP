using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 分页查询工序列表(对应 Java GetPageProcessesQuery)
/// </summary>
public sealed class GetPageProcessesQuery : PagedResultRequestDto, IQuery<PagedResultDto<ProcessDto>>
{
    /// <summary>
    /// 工序类型(可空)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 工序代码(可空)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 工序名称(可空)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询工序列表处理器
/// </summary>
[TransientService]
public sealed class GetPageProcessesQueryHandler : IQueryHandler<GetPageProcessesQuery, PagedResultDto<ProcessDto>>
{
    private readonly IProcessQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工序查询服务</param>
    public GetPageProcessesQueryHandler(IProcessQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ProcessDto>> HandleAsync(GetPageProcessesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
