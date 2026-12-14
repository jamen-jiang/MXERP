using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 查询所有散镜订单工作步骤列表(对应 Java GetRetailOrderWorkStepsQuery)
/// </summary>
public sealed class GetRetailOrderWorkStepsQuery : IQuery<List<RetailOrderWorkStepDto>>
{
}

/// <summary>
/// 查询所有散镜订单工作步骤列表处理器
/// </summary>
[TransientService]
public sealed class GetRetailOrderWorkStepsQueryHandler : IQueryHandler<GetRetailOrderWorkStepsQuery, List<RetailOrderWorkStepDto>>
{
    private readonly IRetailOrderWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单工作步骤查询服务</param>
    public GetRetailOrderWorkStepsQueryHandler(IRetailOrderWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<RetailOrderWorkStepDto>> HandleAsync(GetRetailOrderWorkStepsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
