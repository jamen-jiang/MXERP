using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 分页获取快递单列表
/// </summary>
public sealed class GetPageExpressOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<ExpressOrderDto>>
{
    /// <summary>
    /// 快递单号(模糊)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 客户代码(模糊)
    /// </summary>
    public string? CustomerCode { get; set; }
}

/// <summary>
/// 分页获取快递单列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageExpressOrdersQueryHandler : IQueryHandler<GetPageExpressOrdersQuery, PagedResultDto<ExpressOrderDto>>
{
    private readonly IExpressOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">快递单查询服务</param>
    public GetPageExpressOrdersQueryHandler(IExpressOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ExpressOrderDto>> HandleAsync(GetPageExpressOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
