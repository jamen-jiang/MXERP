using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 按Id查询散镜订单工作步骤(对应 Java GetRetailOrderWorkStepByIdQuery)
/// </summary>
public sealed class GetRetailOrderWorkStepByIdQuery : IQuery<RetailOrderWorkStepDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单工作步骤Id</param>
    public GetRetailOrderWorkStepByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单工作步骤Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 按Id查询散镜订单工作步骤处理器
/// </summary>
[TransientService]
public sealed class GetRetailOrderWorkStepByIdQueryHandler : IQueryHandler<GetRetailOrderWorkStepByIdQuery, RetailOrderWorkStepDto>
{
    private readonly IRetailOrderWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单工作步骤查询服务</param>
    public GetRetailOrderWorkStepByIdQueryHandler(IRetailOrderWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<RetailOrderWorkStepDto> HandleAsync(GetRetailOrderWorkStepByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("散镜订单工作步骤不存在!");
    }
}
