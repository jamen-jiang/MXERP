using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 查询所有产品品牌列表
/// </summary>
public sealed class GetSpuBrandsQuery : IQuery<List<SpuBrandDto>>
{
}

/// <summary>
/// 查询所有产品品牌列表处理器
/// </summary>
[TransientService]
public sealed class GetSpuBrandsQueryHandler : IQueryHandler<GetSpuBrandsQuery, List<SpuBrandDto>>
{
    private readonly ISpuBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetSpuBrandsQueryHandler(ISpuBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SpuBrandDto>> HandleAsync(GetSpuBrandsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
