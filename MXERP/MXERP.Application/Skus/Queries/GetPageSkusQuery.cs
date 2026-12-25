using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Skus.Queries;

/// <summary>
/// 分页获取SKU列表
/// </summary>
public sealed class GetPageSkusQuery : PagedResultRequestDto, IQuery<PagedResultDto<SkuDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// Opc(模糊)
    /// </summary>
    public string? Opc { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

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
/// 分页获取SKU列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSkusQueryHandler : IQueryHandler<GetPageSkusQuery, PagedResultDto<SkuDto>>
{
    private readonly ISkuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">SKU查询服务</param>
    public GetPageSkusQueryHandler(ISkuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SkuDto>> HandleAsync(GetPageSkusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
