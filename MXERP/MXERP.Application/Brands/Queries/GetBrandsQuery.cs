using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Brands.Queries;

/// <summary>
/// 全部品牌查询(下拉框用)
/// </summary>
public sealed class GetBrandsQuery : IQuery<List<BrandDto>>
{
}

/// <summary>
/// 全部品牌查询处理器
/// <para>缓存注解挂在 <see cref="IBrandQueryService"/> 的实现类方法上, 不挂在这里:
/// 处理器由 Messaging 的登记器按接口裸登记, 拿不到 Castle 拦截器。</para>
/// </summary>
[TransientService]
public sealed class GetBrandsQueryHandler : IQueryHandler<GetBrandsQuery, List<BrandDto>>
{
    private readonly IBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetBrandsQueryHandler(IBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<BrandDto>> HandleAsync(GetBrandsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
