using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 按Id查询工作步骤(对应 Java GetWorkStepByIdQuery)
/// </summary>
public sealed class GetWorkStepByIdQuery : IQuery<WorkStepDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工作步骤Id</param>
    public GetWorkStepByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 工作步骤Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 按Id查询工作步骤处理器
/// </summary>
[TransientService]
public sealed class GetWorkStepByIdQueryHandler : IQueryHandler<GetWorkStepByIdQuery, WorkStepDto>
{
    private readonly IWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">工作步骤查询服务</param>
    public GetWorkStepByIdQueryHandler(IWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<WorkStepDto> HandleAsync(GetWorkStepByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("工作步骤不存在!");
    }
}
