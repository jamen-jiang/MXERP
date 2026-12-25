using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Queries;

/// <summary>
/// 分页获取销售SKU列表
/// </summary>
public sealed class GetPageSalesSkusQuery : PagedResultRequestDto, IQuery<PagedResultDto<SalesSkuDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(模糊)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 关键属性过滤条件(键为属性代码, 值为精确匹配值)
    /// </summary>
    public Dictionary<string, string?>? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性过滤条件(键为属性代码, 值为精确匹配值)
    /// </summary>
    public Dictionary<string, string?>? Attributes { get; set; }
}

/// <summary>
/// 分页获取销售SKU列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSalesSkusQueryHandler : IQueryHandler<GetPageSalesSkusQuery, PagedResultDto<SalesSkuDto>>
{
    private readonly ISalesSkuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售SKU查询服务</param>
    public GetPageSalesSkusQueryHandler(ISalesSkuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SalesSkuDto>> HandleAsync(GetPageSalesSkusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
