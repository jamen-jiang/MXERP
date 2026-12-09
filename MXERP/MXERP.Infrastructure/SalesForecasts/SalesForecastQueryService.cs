using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesForecasts.Queries;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>
/// 销售预测查询服务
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
        SalesForecast? model = await _context.SalesForecast
            .Include(x => x.SalesForecastItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (model is null)
        {
            return null;
        }

        Dictionary<long, Store> stores = await GetStoreMapAsync([model.CustomerId], cancellationToken);
        return Map(model, stores.GetValueOrDefault(model.CustomerId));
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesForecastDto>> GetPageAsync(
        GetPageSalesForecastsQuery query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SalesForecast> queryable = _context.SalesForecast;

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!));

        queryable = queryable.WhereIf(query.CustomerId is > 0, x => x.CustomerId == query.CustomerId.GetValueOrDefault());

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.ProjectName), x => x.ProjectName != null && x.ProjectName.Contains(query.ProjectName!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.SalesRegion), x => x.SalesRegion.Contains(query.SalesRegion!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Salesperson), x => x.Salesperson.Contains(query.Salesperson!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status!)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(SalesForecastStatusEnum.Canceled));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.SalesCode), x => x.SalesForecastItems.Any(item => item.SalesCode.Contains(query.SalesCode!)));

        queryable = queryable.WhereIf(query.LaunchDateStart is not null, x => x.LaunchDate >= query.LaunchDateStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.LaunchDateEnd is not null, x => x.LaunchDate <= query.LaunchDateEnd.GetValueOrDefault());

        queryable = queryable.WhereIf(query.CreationTimeStart is not null, x => x.CreationTime >= query.CreationTimeStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.CreationTimeEnd is not null, x => x.CreationTime <= query.CreationTimeEnd.GetValueOrDefault());

        long totalCount = await queryable.LongCountAsync(cancellationToken);
        List<SalesForecast> models = await queryable
            .Include(x => x.SalesForecastItems)
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        Dictionary<long, Store> stores = await GetStoreMapAsync(models.Select(x => x.CustomerId), cancellationToken);
        List<SalesForecastDto> items = models
            .Select(x => Map(x, stores.GetValueOrDefault(x.CustomerId)))
            .ToList();

        return new PagedResultDto<SalesForecastDto>(totalCount, items);
    }

    private async Task<Dictionary<long, Store>> GetStoreMapAsync(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        List<long> storeIds = ids.Where(x => x > 0).Distinct().ToList();
        if (storeIds.Count == 0)
        {
            return [];
        }

        List<Store> stores = await _context.Store
            .Where(x => storeIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        return stores.ToDictionary(x => x.Id);
    }

    private static SalesForecastDto Map(SalesForecast model, Store? store)
    {
        List<SalesForecastItemDto> items = model.SalesForecastItems
            .Select(x => new SalesForecastItemDto
            {
                Id = x.Id,
                SalesCode = x.SalesCode,
                SalesName = x.SalesName,
                BrandCode = x.BrandCode,
                Type = x.Type,
                Month1Qty = x.Month1Qty,
                Month2Qty = x.Month2Qty,
                Month3Qty = x.Month3Qty,
                Month4Qty = x.Month4Qty,
                Month5Qty = x.Month5Qty,
                Month6Qty = x.Month6Qty,
                TotalQty = x.TotalQty,
            })
            .ToList();

        return new SalesForecastDto
        {
            Id = model.Id,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
            Number = model.Number,
            LaunchDate = model.LaunchDate,
            CustomerId = model.CustomerId,
            CustomerCode = store?.Code,
            CustomerName = store?.Name,
            ProjectName = model.ProjectName,
            SalesRegion = model.SalesRegion,
            Salesperson = model.Salesperson,
            Status = model.Status,
            TotalQty = items.Sum(x => x.TotalQty),
            ItemCount = items.Count,
            Items = items,
        };
    }
}