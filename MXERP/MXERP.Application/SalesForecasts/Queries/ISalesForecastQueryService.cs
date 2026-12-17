using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Queries;

/// <summary>
/// 销售预估查询服务
/// </summary>
public interface ISalesForecastQueryService
{
    Task<SalesForecastDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<SalesForecastDto>> GetPageAsync(GetPageSalesForecastsQuery query, CancellationToken cancellationToken = default);
}

