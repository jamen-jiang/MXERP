using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 分页查询散镜订单工作步骤列表(对应 Java GetPageRetailOrderWorkStepsQuery)
/// </summary>
public sealed class GetPageRetailOrderWorkStepsQuery : PagedResultRequestDto, IQuery<PagedResultDto<RetailOrderWorkStepDto>>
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
/// 分页查询散镜订单工作步骤列表处理器
/// </summary>
[TransientService]
public sealed class GetPageRetailOrderWorkStepsQueryHandler : IQueryHandler<GetPageRetailOrderWorkStepsQuery, PagedResultDto<RetailOrderWorkStepDto>>
{
    private readonly IRetailOrderWorkStepQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单工作步骤查询服务</param>
    public GetPageRetailOrderWorkStepsQueryHandler(IRetailOrderWorkStepQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<RetailOrderWorkStepDto>> HandleAsync(GetPageRetailOrderWorkStepsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
