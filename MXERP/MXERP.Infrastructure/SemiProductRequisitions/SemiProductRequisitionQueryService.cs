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
        Dictionary<long, Supplier> suppliers = await GetSupplierMapAsync(model.SemiProductRequisitionItems.SelectMany(x => x.Skus).Select(x => x.SupplierId), cancellationToken);

        return Map(model, stores.GetValueOrDefault(model.CustomerId), forecastNumbers.GetValueOrDefault(model.SalesForecastId), suppliers);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SemiProductRequisitionDto>> GetPageAsync(
        GetPageSemiProductRequisitionsQuery query,
        CancellationToken cancellationToken = default)
    {
        var queryable = _context.SemiProductRequisition
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(query.SalesForecastId is > 0, x => x.SalesForecastId == query.SalesForecastId.GetValueOrDefault())
            .WhereIf(query.CustomerId is > 0, x => x.CustomerId == query.CustomerId.GetValueOrDefault())
            .WhereIf(!query.Applicant.IsNullOrWhiteSpace(), x => x.Applicant.Contains(query.Applicant!))
            .WhereIf(!query.ApplicationRegion.IsNullOrWhiteSpace(), x => x.ApplicationRegion.Contains(query.ApplicationRegion!))
            .WhereIf(!query.StorageRegion.IsNullOrWhiteSpace(), x => x.StorageRegion.Contains(query.StorageRegion!))
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Status == query.Status!)
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Status != nameof(SemiProductRequisitionStatusEnum.Canceled));

        List<long> forecastIds = query.SalesForecastNumber.IsNullOrWhiteSpace()
            ? new List<long>()
            : await _context.SalesForecast
                .Where(x => x.Number.Contains(query.SalesForecastNumber!))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

        queryable = queryable.WhereIf(!query.SalesForecastNumber.IsNullOrWhiteSpace(), x => forecastIds.Contains(x.SalesForecastId));

        queryable = queryable.WhereIf(query.ApplicationTimeStart is not null, x => x.ApplicationTime >= query.ApplicationTimeStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.ApplicationTimeEnd is not null, x => x.ApplicationTime <= query.ApplicationTimeEnd.GetValueOrDefault());

        queryable = queryable.WhereIf(query.DeliveryTimeStart is not null, x => x.DeliveryTime >= query.DeliveryTimeStart.GetValueOrDefault());

        queryable = queryable.WhereIf(query.DeliveryTimeEnd is not null, x => x.DeliveryTime <= query.DeliveryTimeEnd.GetValueOrDefault());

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
        Dictionary<long, Supplier> suppliers = await GetSupplierMapAsync(models.SelectMany(x => x.SemiProductRequisitionItems).SelectMany(x => x.Skus).Select(x => x.SupplierId), cancellationToken);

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
            .Where(x => !x.IsDeleted)
            .Select(x =>
            {
                List<SemiProductRequisitionItemSkuDto> skus = x.Skus
                    .Where(s => !s.IsDeleted)
                    .Select(s =>
                    {
                        Supplier? supplier = suppliers.GetValueOrDefault(s.SupplierId);
                        return new SemiProductRequisitionItemSkuDto
                        {
                            Id = s.Id,
                            SpuCode = s.SpuCode,
                            Diameter = s.SpecAttributes?.Diameter ?? 0,
                            Base = s.SpecAttributes?.Base ?? 0,
                            Add = s.SpecAttributes?.Add ?? 0,
                            EyeType = s.SpecAttributes?.EyeType,
                            SupplierId = s.SupplierId,
                            SupplierCode = supplier?.Code,
                            SupplierName = supplier?.Name,
                            Forecast = s.Forecast,
                            RequisitionQty = s.RequisitionQty,
                            Price = s.Price,
                        };
                    })
                    .ToList();

                return new SemiProductRequisitionItemDto
                {
                    Id = x.Id,
                    SalesCode = x.SalesCode,
                    Forecast = x.Forecast,
                    TotalForecast = skus.Sum(s => s.Forecast),
                    TotalRequisitionQty = skus.Sum(s => s.RequisitionQty),
                    Skus = skus,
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
            ApplicationTime = model.ApplicationTime,
            StorageRegion = model.StorageRegion,
            DeliveryTime = model.DeliveryTime,
            ApplicationReason = model.ApplicationReason,
            Remark = model.Remark,
            Status = model.Status,
            TotalForecast = items.Sum(x => x.Forecast),
            TotalRequisitionQty = items.Sum(x => x.TotalRequisitionQty),
            ItemCount = items.Count,
            Items = items,
        };
    }
}