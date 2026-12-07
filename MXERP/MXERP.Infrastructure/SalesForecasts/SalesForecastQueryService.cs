using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesForecasts.Queries;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>销售预测查询服务</summary>
[ScopedService]
public sealed class SalesForecastQueryService : ISalesForecastQueryService
{
    private readonly IReadOnlyRepository<SalesForecast> _salesForecasts;
    private readonly IReadOnlyRepository<Store> _stores;

    public SalesForecastQueryService(
        IReadOnlyRepository<SalesForecast> salesForecasts,
        IReadOnlyRepository<Store> stores)
    {
        _salesForecasts = salesForecasts;
        _stores = stores;
    }

    /// <inheritdoc />
    public async Task<SalesForecastDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesForecast> queryable = await _salesForecasts.GetQueryableAsync();
        SalesForecast? model = await queryable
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
        IQueryable<SalesForecast> queryable = await _salesForecasts.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            queryable = queryable.Where(x => x.Number.Contains(query.Number));
        }

        if (query.CustomerId is > 0)
        {
            queryable = queryable.Where(x => x.CustomerId == query.CustomerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.ProjectName))
        {
            queryable = queryable.Where(x => x.ProjectName != null && x.ProjectName.Contains(query.ProjectName));
        }

        if (!string.IsNullOrWhiteSpace(query.SalesRegion))
        {
            queryable = queryable.Where(x => x.SalesRegion.Contains(query.SalesRegion));
        }

        if (!string.IsNullOrWhiteSpace(query.Salesperson))
        {
            queryable = queryable.Where(x => x.Salesperson.Contains(query.Salesperson));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            queryable = queryable.Where(x => x.Status == query.Status);
        }
        else
        {
            queryable = queryable.Where(x => x.Status != nameof(SalesForecastStatusEnum.Canceled));
        }

        if (!string.IsNullOrWhiteSpace(query.SalesCode))
        {
            queryable = queryable.Where(x => x.SalesForecastItems.Any(item => item.SalesCode.Contains(query.SalesCode)));
        }

        if (query.LaunchDateStart is not null)
        {
            queryable = queryable.Where(x => x.LaunchDate >= query.LaunchDateStart.Value);
        }

        if (query.LaunchDateEnd is not null)
        {
            queryable = queryable.Where(x => x.LaunchDate <= query.LaunchDateEnd.Value);
        }

        if (query.CreatedOnStart is not null)
        {
            queryable = queryable.Where(x => x.CreationTime >= query.CreatedOnStart.Value);
        }

        if (query.CreatedOnEnd is not null)
        {
            queryable = queryable.Where(x => x.CreationTime <= query.CreatedOnEnd.Value);
        }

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

        IQueryable<Store> queryable = await _stores.GetQueryableAsync();
        List<Store> stores = await queryable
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