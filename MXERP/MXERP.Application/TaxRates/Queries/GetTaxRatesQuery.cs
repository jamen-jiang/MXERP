using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 全部税率查询(下拉框用)
/// </summary>
public sealed class GetTaxRatesQuery : IQuery<List<TaxRateDto>>
{
}

/// <summary>
/// 全部税率查询处理器
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable 的位置), 这一层不缓存。</para>
/// </summary>
[TransientService]
public sealed class GetTaxRatesQueryHandler : IQueryHandler<GetTaxRatesQuery, List<TaxRateDto>>
{
    private readonly ITaxRateQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">税率查询服务</param>
    public GetTaxRatesQueryHandler(ITaxRateQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<TaxRateDto>> HandleAsync(GetTaxRatesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
