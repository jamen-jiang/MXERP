using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 查询所有工作步骤列表(对应 Java GetWorkStepsQuery)
/// </summary>
public sealed class GetWorkStepsQuery : IQuery<List<WorkStepDto>>
{
}

/// <summary>
/// 查询所有工作步骤列表处理器
/// </summary>
[TransientService]
public sealed class GetWorkStepsQueryHandler : IQueryHandler<GetWorkStepsQuery, List<WorkStepDto>>
{
    private readonly IWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工作步骤查询服务</param>
    public GetWorkStepsQueryHandler(IWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<WorkStepDto>> HandleAsync(GetWorkStepsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
