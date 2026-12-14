using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 按(销售产品, 产品)解析路线工序(供后续建工单复用)
/// </summary>
public sealed class GetRoutingStepsBySalesSpuQuery : IQuery<List<RoutingStepDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetRoutingStepsBySalesSpuQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="spuId">产品Id</param>
    public GetRoutingStepsBySalesSpuQuery(long salesSpuId, long spuId)
    {
        SalesSpuId = salesSpuId;
        SpuId = spuId;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }
}

/// <summary>
/// 按(销售产品, 产品)解析路线工序查询处理器
/// </summary>
[TransientService]
public sealed class GetRoutingStepsBySalesSpuQueryHandler : IQueryHandler<GetRoutingStepsBySalesSpuQuery, List<RoutingStepDto>>
{
    private readonly IRoutingSalesSpuQueryService _salesSpuQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuQueryService">销售产品路线查询服务</param>
    public GetRoutingStepsBySalesSpuQueryHandler(IRoutingSalesSpuQueryService salesSpuQueryService)
    {
        _salesSpuQueryService = salesSpuQueryService;
    }

    /// <inheritdoc />
    public Task<List<RoutingStepDto>> HandleAsync(GetRoutingStepsBySalesSpuQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _salesSpuQueryService.GetRoutingStepsBySalesSpuIdAndSpuIdAsync(query.SalesSpuId, query.SpuId, cancellationToken);
    }
}
