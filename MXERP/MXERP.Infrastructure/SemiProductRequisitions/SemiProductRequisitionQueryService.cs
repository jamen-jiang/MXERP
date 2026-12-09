using Microsoft.EntityFrameworkCore;
using MXERP.Application.SemiProductRequisitions.Queries;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请查询服务
/// </summary>
[ScopedService]
public sealed class SemiProductRequisitionQueryService : ISemiProductRequisitionQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    public SemiProductRequisitionQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SemiProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        SemiProductRequisition? model = await _context.SemiProductRequisition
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
        IQueryable<SemiProductRequisition> queryable = _context.SemiProductRequisition;

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!));

        queryable = queryable.WhereIf(query.SalesForecastId is > 0, x => x.SalesForecastId == query.SalesForecastId.GetValueOrDefault());

        queryable = queryable.WhereIf(query.CustomerId is > 0, x => x.CustomerId == query.CustomerId.GetValueOrDefault());

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Applicant), x => x.Applicant.Contains(query.Applicant!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.ApplicationRegion), x => x.ApplicationRegion.Contains(query.ApplicationRegion!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.StorageRegion), x => x.StorageRegion.Contains(query.StorageRegion!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status!)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(SemiProductRequisitionStatusEnum.Canceled));

        List<long> forecastIds = string.IsNullOrWhiteSpace(query.SalesForecastNumber)
            ? new List<long>()
            : await _context.SalesForecast
                .Where(x => x.Number.Contains(query.SalesForecastNumber!))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.SalesForecastNumber), x => forecastIds.Contains(x.SalesForecastId));

        queryable = queryable.WhereIf(query.RequestDeliveryDateStart is not null, x => x.RequestDeliveryDate >= query.RequestDeliveryDateStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.RequestDeliveryDateEnd is not null, x => x.RequestDeliveryDate <= query.RequestDeliveryDateEnd.GetValueOrDefault());

        queryable = queryable.WhereIf(query.CreationTimeStart is not null, x => x.CreationTime >= query.CreationTimeStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.CreationTimeEnd is not null, x => x.CreationTime <= query.CreationTimeEnd.GetValueOrDefault());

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

        return (await _context.Store.Where(x => storeIds.Contains(x.Id)).ToListAsync(cancellationToken)).ToDictionary(x => x.Id);
    }

    private async Task<Dictionary<long, string>> GetForecastNumberMapAsync(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        List<long> forecastIds = ids.Where(x => x > 0).Distinct().ToList();
        if (forecastIds.Count == 0)
        {
            return [];
        }

        return (await _context.SalesForecast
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

        return (await _context.Supplier.Where(x => supplierIds.Contains(x.Id)).ToListAsync(cancellationToken)).ToDictionary(x => x.Id);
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
                    SpuCode = x.SpuCode,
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