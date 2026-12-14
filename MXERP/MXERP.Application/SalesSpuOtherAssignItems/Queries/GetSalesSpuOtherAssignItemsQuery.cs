using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 获取销售产品其他分配项列表
/// </summary>
public sealed class GetSalesSpuOtherAssignItemsQuery : IQuery<List<SalesSpuOtherAssignItemDto>>
{
}

/// <summary>
/// 获取销售产品其他分配项列表查询处理器
/// </summary>
[TransientService]
public sealed class GetSalesSpuOtherAssignItemsQueryHandler : IQueryHandler<GetSalesSpuOtherAssignItemsQuery, List<SalesSpuOtherAssignItemDto>>
{
    private readonly ISalesSpuOtherAssignItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetSalesSpuOtherAssignItemsQueryHandler(ISalesSpuOtherAssignItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SalesSpuOtherAssignItemDto>> HandleAsync(GetSalesSpuOtherAssignItemsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
