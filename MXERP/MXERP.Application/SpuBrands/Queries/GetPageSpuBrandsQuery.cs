using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 分页查询产品品牌列表
/// </summary>
public sealed class GetPageSpuBrandsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SpuBrandDto>>
{
    /// <summary>
    /// 品牌代码(可空)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 品牌名称(可空)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询产品品牌列表处理器
/// </summary>
[TransientService]
public sealed class GetPageSpuBrandsQueryHandler : IQueryHandler<GetPageSpuBrandsQuery, PagedResultDto<SpuBrandDto>>
{
    private readonly ISpuBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetPageSpuBrandsQueryHandler(ISpuBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SpuBrandDto>> HandleAsync(GetPageSpuBrandsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
