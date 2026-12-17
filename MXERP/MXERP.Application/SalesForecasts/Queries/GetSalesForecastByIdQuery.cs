using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Queries;

/// <summary>
/// 按Id查询销售预估
/// </summary>
public sealed record GetSalesForecastByIdQuery(long Id) : IQuery<SalesForecastDto?>;

/// <summary>
/// 按Id查询销售预估处理器
/// </summary>
[TransientService]
public sealed class GetSalesForecastByIdQueryHandler : IQueryHandler<GetSalesForecastByIdQuery, SalesForecastDto?>
{
    private readonly ISalesForecastQueryService _queryService;
    public GetSalesForecastByIdQueryHandler(ISalesForecastQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<SalesForecastDto?> HandleAsync(GetSalesForecastByIdQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetByIdAsync(query.Id, cancellationToken);
    }
}