using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 全部币种查询(下拉框用)
/// </summary>
public sealed class GetCurrenciesQuery : IQuery<List<CurrencyDto>>
{
}

/// <summary>
/// 全部币种查询处理器
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable 的位置), 这一层不缓存。</para>
/// </summary>
[TransientService]
public sealed class GetCurrenciesQueryHandler : IQueryHandler<GetCurrenciesQuery, List<CurrencyDto>>
{
    private readonly ICurrencyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">币种查询服务</param>
    public GetCurrenciesQueryHandler(ICurrencyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<CurrencyDto>> HandleAsync(GetCurrenciesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
