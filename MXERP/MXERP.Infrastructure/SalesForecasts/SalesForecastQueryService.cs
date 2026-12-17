using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesForecasts.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.SalesForecasts;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>
/// 销售预估查询服务
/// </summary>
[ScopedService]
public sealed class SalesForecastQueryService : ISalesForecastQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    public SalesForecastQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SalesForecastDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.SalesForecastSummary
            .Where(x => x.SalesForecast.Id == id)
            .ProjectToType<SalesForecastDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesForecastDto>> GetPageAsync(
        GetPageSalesForecastsQuery query,
        CancellationToken cancellationToken = default)
    {
        var queryable = _context.SalesForecastSummary
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.SalesForecast.Number.Contains(query.Number!))
            .WhereIf(query.DepartmentId is > 0, x => x.SalesForecast.DepartmentId == query.DepartmentId.GetValueOrDefault())
            .WhereIf(query.CustomerId is > 0, x => x.SalesForecast.CustomerId == query.CustomerId.GetValueOrDefault())
            .WhereIf(!query.ProjectName.IsNullOrWhiteSpace(), x => x.SalesForecast.ProjectName != null && x.SalesForecast.ProjectName.Contains(query.ProjectName!))
            .WhereIf(!query.SalesRegion.IsNullOrWhiteSpace(), x => x.SalesForecast.SalesRegion.Contains(query.SalesRegion!))
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.SalesForecast.Status == query.Status!)
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.SalesForecast.Status != nameof(SalesForecastStatusEnum.Canceled))
            .WhereIf(!query.SalesCode.IsNullOrWhiteSpace(), x => x.SalesForecast.SalesForecastItems.Any(item => item.SalesCode.Contains(query.SalesCode!)))
            .WhereIf(query.LaunchTimeStart is not null, x => x.SalesForecast.LaunchTime >= query.LaunchTimeStart.GetValueOrDefault())
            .WhereIf(query.LaunchTimeEnd is not null, x => x.SalesForecast.LaunchTime <= query.LaunchTimeEnd.GetValueOrDefault())
            .WhereIf(query.CreationTimeStart is not null, x => x.SalesForecast.CreationTime >= query.CreationTimeStart.GetValueOrDefault())
            .WhereIf(query.CreationTimeEnd is not null, x => x.SalesForecast.CreationTime <= query.CreationTimeEnd.GetValueOrDefault());

        long totalCount = await queryable.LongCountAsync(cancellationToken);
        List<SalesForecastDto> items = await queryable
            .OrderByDescending(x => x.SalesForecast.CreationTime)
            .PageBy(query)
            .ProjectToType<SalesForecastDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SalesForecastDto>(totalCount, items);
    }
}
