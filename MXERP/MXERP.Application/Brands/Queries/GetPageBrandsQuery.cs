using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.Brands.Queries;

/// <summary>
/// 分页查询品牌: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageBrandsQuery : PagedResultRequestDto, IQuery<PagedResultDto<BrandDto>>
{
    /// <summary>
    /// 品牌代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 品牌名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询品牌处理器
/// </summary>
public sealed class GetPageBrandsQueryHandler : IQueryHandler<GetPageBrandsQuery, PagedResultDto<BrandDto>>
{
    private readonly IBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetPageBrandsQueryHandler(IBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<BrandDto>> HandleAsync(GetPageBrandsQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
