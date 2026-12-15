using MXERP.Application.Common.Dtos;
using MXERP.Application.Skus.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Basics.Queries;

/// <summary>
/// 取 Sku 度数区间: 对应 Java 侧 GetSkusQuery
/// </summary>
/// <remarks>
/// 销售产品Id 优先, 其次产品Id, 两者都为空返回空列表。
/// </remarks>
public sealed class GetSkusQuery : IQuery<List<SkuRangeDto>>
{
    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }
}

/// <summary>
/// 取 Sku 度数区间处理器
/// </summary>
[TransientService]
public sealed class GetSkusQueryHandler : IQueryHandler<GetSkusQuery, List<SkuRangeDto>>
{
    private readonly ISkuQueryService _skuQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuQueryService">Sku 区间查询服务</param>
    public GetSkusQueryHandler(ISkuQueryService skuQueryService)
    {
        _skuQueryService = skuQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    public Task<List<SkuRangeDto>> HandleAsync(GetSkusQuery query, CancellationToken cancellationToken)
    {
        if (query.SalesSpuId.HasValue)
        {
            return _skuQueryService.GetSkuRangeBySalesSpuIdsAsync([query.SalesSpuId.Value], cancellationToken);
        }

        if (query.SpuId.HasValue)
        {
            return _skuQueryService.GetSkuRangesBySpuIdsAsync([query.SpuId.Value], cancellationToken);
        }

        return Task.FromResult<List<SkuRangeDto>>([]);
    }
}
