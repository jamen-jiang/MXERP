using Microsoft.EntityFrameworkCore;
using MXERP.Application.SemiProductRequisitions.Queries;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>半成品申请查询服务</summary>
[ScopedService]
public sealed class SemiProductRequisitionQueryService : ISemiProductRequisitionQueryService
{
    private readonly IReadOnlyRepository<SemiProductRequisition> _requisitions;
    private readonly IReadOnlyRepository<Store> _stores;
    private readonly IReadOnlyRepository<SalesForecast> _salesForecasts;
    private readonly IReadOnlyRepository<Supplier> _suppliers;

    public SemiProductRequisitionQueryService(
        IReadOnlyRepository<SemiProductRequisition> requisitions,
        IReadOnlyRepository<Store> stores,
        IReadOnlyRepository<SalesForecast> salesForecasts,
        IReadOnlyRepository<Supplier> suppliers)
    {
        _requisitions = requisitions;
        _stores = stores;
        _salesForecasts = salesForecasts;
        _suppliers = suppliers;
    }

    /// <inheritdoc />
    public async Task<SemiProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SemiProductRequisition> queryable = await _requisitions.GetQueryableAsync();
        SemiProductRequisition? model = await queryable
            .Include(x => x.SemiProductRequisitionItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (model is null)
        {
            return null;
        }

        Dictionary<long, Store> stores = await GetStoreMapAsync([model.CustomerId], cancellationToken);
        Dictionary<long, string> forecastNumbers = await GetForecastNumberMapAsync([model.SalesForecastId], cancellationToken);
        Dictionary<long, Supplier> suppliers = await GetSupplierMapAsync(model.SemiProductRequisitionItems.Select(x => x.SupplierId), cancellationToken);

        return Map(model, stores.GetValueOrDefault(model.CustomerId), forecastNumbers.GetValueOrDefault(model.SalesForecastId), suppliers);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SemiProductRequisitionDto>> GetPageAsync(
        GetPageSemiProductRequisitionsQuery query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SemiProductRequisition> queryable = await _requisitions.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            queryable = queryable.Where(x => x.Number.Contains(query.Number));
        }

        if (query.SalesForecastId is > 0)
        {
            queryable = queryable.Where(x => x.SalesForecastId == query.SalesForecastId.Value);
        }

        if (query.CustomerId is > 0)
        {
            queryable = queryable.Where(x => x.CustomerId == query.CustomerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Applicant))
        {
            queryable = queryable.Where(x => x.Applicant.Contains(query.Applicant));
        }

        if (!string.IsNullOrWhiteSpace(query.ApplicationRegion))
        {
            queryable = queryable.Where(x => x.ApplicationRegion.Contains(query.ApplicationRegion));
        }

        if (!string.IsNullOrWhiteSpace(query.StorageRegion))
        {
            queryable = queryable.Where(x => x.StorageRegion.Contains(query.StorageRegion));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            queryable = queryable.Where(x => x.Status == query.Status);
        }
        else
        {
            queryable = queryable.Where(x => x.Status != nameof(SemiProductRequisitionStatusEnum.Canceled));
        }

        if (!string.IsNullOrWhiteSpace(query.SalesForecastNumber))
        {
            IQueryable<SalesForecast> forecasts = await _salesForecasts.GetQueryableAsync();
            List<long> forecastIds = await forecasts
                .Where(x => x.Number.Contains(query.SalesForecastNumber))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
            queryable = queryable.Where(x => forecastIds.Contains(x.SalesForecastId));
        }

        if (query.RequestDeliveryDateStart is not null)
        {
            queryable = queryable.Where(x => x.RequestDeliveryDate >= query.RequestDeliveryDateStart.Value);
        }

        if (query.RequestDeliveryDateEnd is not null)
        {
            queryable = queryable.Where(x => x.RequestDeliveryDate <= query.RequestDeliveryDateEnd.Value);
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
        List<SemiProductRequisition> models = await queryable
            .Include(x => x.SemiProductRequisitionItems)
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        Dictionary<long, Store> stores = await GetStoreMapAsync(models.Select(x => x.CustomerId), cancellationToken);
        Dictionary<long, string> forecastNumbers = await GetForecastNumberMapAsync(models.Select(x => x.SalesForecastId), cancellationToken);
        Dictionary<long, Supplier> suppliers = await GetSupplierMapAsync(models.SelectMany(x => x.SemiProductRequisitionItems).Select(x => x.SupplierId), cancellationToken);

        List<SemiProductRequisitionDto> items = models
            .Select(x => Map(x, stores.GetValueOrDefault(x.CustomerId), forecastNumbers.GetValueOrDefault(x.SalesForecastId), suppliers))
            .ToList();

        return new PagedResultDto<SemiProductRequisitionDto>(totalCount, items);
    }

    private async Task<Dictionary<long, Store>> GetStoreMapAsync(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        List<long> storeIds = ids.Where(x => x > 0).Distinct().ToList();
        if (storeIds.Count == 0)
        {
            return [];
        }

        IQueryable<Store> queryable = await _stores.GetQueryableAsync();
        return (await queryable.Where(x => storeIds.Contains(x.Id)).ToListAsync(cancellationToken)).ToDictionary(x => x.Id);
    }

    private async Task<Dictionary<long, string>> GetForecastNumberMapAsync(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        List<long> forecastIds = ids.Where(x => x > 0).Distinct().ToList();
        if (forecastIds.Count == 0)
        {
            return [];
        }

        IQueryable<SalesForecast> queryable = await _salesForecasts.GetQueryableAsync();
        return (await queryable
            .Where(x => forecastIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Number })
            .ToListAsync(cancellationToken))
            .ToDictionary(x => x.Id, x => x.Number);
    }

    private async Task<Dictionary<long, Supplier>> GetSupplierMapAsync(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        List<long> supplierIds = ids.Where(x => x > 0).Distinct().ToList();
        if (supplierIds.Count == 0)
        {
            return [];
        }

        IQueryable<Supplier> queryable = await _suppliers.GetQueryableAsync();
        return (await queryable.Where(x => supplierIds.Contains(x.Id)).ToListAsync(cancellationToken)).ToDictionary(x => x.Id);
    }

    private static SemiProductRequisitionDto Map(
        SemiProductRequisition model,
        Store? store,
        string? salesForecastNumber,
        Dictionary<long, Supplier> suppliers)
    {
        List<SemiProductRequisitionItemDto> items = model.SemiProductRequisitionItems
            .Select(x =>
            {
                Supplier? supplier = suppliers.GetValueOrDefault(x.SupplierId);
                return new SemiProductRequisitionItemDto
                {
                    Id = x.Id,
                    SemiFinishCode = x.SemiFinishCode,
                    Diameter = x.Diameter,
                    Base = x.Base,
                    SupplierId = x.SupplierId,
                    SupplierCode = supplier?.Code,
                    SupplierName = supplier?.Name,
                    Forecast = x.Forecast,
                    RequisitionNumber = x.RequisitionNumber,
                    Price = x.Price,
                };
            })
            .ToList();

        return new SemiProductRequisitionDto
        {
            Id = model.Id,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
            Number = model.Number,
            SalesForecastId = model.SalesForecastId,
            SalesForecastNumber = salesForecastNumber,
            CustomerId = model.CustomerId,
            CustomerCode = store?.Code,
            CustomerName = store?.Name,
            Applicant = model.Applicant,
            ApplicationRegion = model.ApplicationRegion,
            StorageRegion = model.StorageRegion,
            RequestDeliveryDate = model.RequestDeliveryDate,
            ApplicationReason = model.ApplicationReason,
            Remark = model.Remark,
            Status = model.Status,
            TotalForecast = items.Sum(x => x.Forecast),
            ItemCount = items.Count,
            Items = items,
        };
    }
}