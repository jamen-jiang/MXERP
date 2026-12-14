using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 分页查询工作步骤列表(对应 Java GetPageWorkStepsQuery)
/// </summary>
public sealed class GetPageWorkStepsQuery : PagedResultRequestDto, IQuery<PagedResultDto<WorkStepDto>>
{
    /// <summary>
    /// 代码(模糊匹配, 可空)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 名称(模糊匹配, 可空)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询工作步骤列表处理器
/// </summary>
[TransientService]
public sealed class GetPageWorkStepsQueryHandler : IQueryHandler<GetPageWorkStepsQuery, PagedResultDto<WorkStepDto>>
{
    private readonly IWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工作步骤查询服务</param>
    public GetPageWorkStepsQueryHandler(IWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<WorkStepDto>> HandleAsync(GetPageWorkStepsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
