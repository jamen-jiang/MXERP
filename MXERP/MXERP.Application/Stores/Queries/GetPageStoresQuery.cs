using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 分页查询门店: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageStoresQuery : PagedResultRequestDto, IQuery<PagedResultDto<StoreDto>>
{
    /// <summary>
    /// 客户分组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 门店代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 门店名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询门店处理器
/// </summary>
[TransientService]
public sealed class GetPageStoresQueryHandler : IQueryHandler<GetPageStoresQuery, PagedResultDto<StoreDto>>
{
    private readonly IStoreQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">门店查询服务</param>
    public GetPageStoresQueryHandler(IStoreQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<StoreDto>> HandleAsync(GetPageStoresQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
