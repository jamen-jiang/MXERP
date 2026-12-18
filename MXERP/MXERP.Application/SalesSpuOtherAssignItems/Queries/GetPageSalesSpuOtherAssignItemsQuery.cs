using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 分页获取销售产品其他分配项列表
/// </summary>
public sealed class GetPageSalesSpuOtherAssignItemsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SalesSpuOtherAssignItemDto>>
{
    /// <summary>
    /// 客户分组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(可空)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 焗色(可空)
    /// </summary>
    public string? Coating { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }
}

/// <summary>
/// 分页获取销售产品其他分配项列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSalesSpuOtherAssignItemsQueryHandler : IQueryHandler<GetPageSalesSpuOtherAssignItemsQuery, PagedResultDto<SalesSpuOtherAssignItemDto>>
{
    private readonly ISalesSpuOtherAssignItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetPageSalesSpuOtherAssignItemsQueryHandler(ISalesSpuOtherAssignItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SalesSpuOtherAssignItemDto>> HandleAsync(GetPageSalesSpuOtherAssignItemsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
