using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Spus.Queries;

/// <summary>
/// 分页获取产品列表
/// </summary>
public sealed class GetPageSpusQuery : PagedResultRequestDto, IQuery<PagedResultDto<SpuDto>>
{
    /// <summary>
    /// 产品类型(必填)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long? BrandId { get; set; }

    /// <summary>
    /// 产品代码(模糊)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 产品名称(模糊)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 属性过滤条件(键为属性代码, 值为精确匹配值)
    /// </summary>
    public Dictionary<string, string?>? Attributes { get; set; }
}

/// <summary>
/// 分页获取产品列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSpusQueryHandler : IQueryHandler<GetPageSpusQuery, PagedResultDto<SpuDto>>
{
    private readonly ISpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">产品查询服务</param>
    public GetPageSpusQueryHandler(ISpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SpuDto>> HandleAsync(GetPageSpusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
