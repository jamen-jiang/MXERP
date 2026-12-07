using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductRequisitions.Queries;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.EndProductRequisitions;

/// <summary>成品备货申请查询服务</summary>
[ScopedService]
public sealed class EndProductRequisitionQueryService : IEndProductRequisitionQueryService
{
    private readonly IReadOnlyRepository<EndProductRequisition> _requisitions;
    private readonly IReadOnlyRepository<Store> _stores;

    public EndProductRequisitionQueryService(
        IReadOnlyRepository<EndProductRequisition> requisitions,
        IReadOnlyRepository<Store> stores)
    {
        _requisitions = requisitions;
        _stores = stores;
    }

    /// <inheritdoc />
    public async Task<EndProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<EndProductRequisition> queryable = await _requisitions.GetQueryableAsync();
        EndProductRequisition? model = await queryable
            .Include(x => x.EndProductRequisitionItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (model is null)
        {
            return null;
        }

        Dictionary<long, Store> stores = await GetStoreMapAsync([model.CustomerId], cancellationToken);
        return Map(model, stores.GetValueOrDefault(model.CustomerId));
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductRequisitionDto>> GetPageAsync(
        GetPageEndProductRequisitionsQuery query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<EndProductRequisition> queryable = await _requisitions.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            queryable = queryable.Where(x => x.Number.Contains(query.Number));
        }

        if (query.CustomerId is > 0)
        {
            queryable = queryable.Where(x => x.CustomerId == query.CustomerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Applicant))
        {
            queryable = queryable.Where(x => x.Applicant.Contains(query.Applicant));
        }

        if (!string.IsNullOrWhiteSpace(query.ApplicationDepartment))
        {
            queryable = queryable.Where(x => x.ApplicationDepartment.Contains(query.ApplicationDepartment));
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
            queryable = queryable.Where(x => x.Status != nameof(EndProductRequisitionStatusEnum.Canceled));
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
        List<EndProductRequisition> models = await queryable
            .Include(x => x.EndProductRequisitionItems)
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        Dictionary<long, Store> stores = await GetStoreMapAsync(models.Select(x => x.CustomerId), cancellationToken);
        List<EndProductRequisitionDto> items = models
            .Select(x => Map(x, stores.GetValueOrDefault(x.CustomerId)))
            .ToList();

        return new PagedResultDto<EndProductRequisitionDto>(totalCount, items);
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

    private static EndProductRequisitionDto Map(EndProductRequisition model, Store? store)
    {
        List<EndProductRequisitionItemDto> items = model.EndProductRequisitionItems
            .Select(x => new EndProductRequisitionItemDto
            {
                Id = x.Id,
                SpuCode = x.SpuCode,
                Description = x.Description,
                Month1Qty = x.Month1Qty,
                Month2Qty = x.Month2Qty,
                Month3Qty = x.Month3Qty,
                Month4Qty = x.Month4Qty,
                Month5Qty = x.Month5Qty,
                Month6Qty = x.Month6Qty,
                TotalQty = x.TotalQty,
                Price = x.Price,
                MinSph = x.MinSph,
                MaxSph = x.MaxSph,
                MinCyl = x.MinCyl,
                MaxCyl = x.MaxCyl,
            })
            .ToList();

        return new EndProductRequisitionDto
        {
            Id = model.Id,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
            Number = model.Number,
            ApplicationDepartment = model.ApplicationDepartment,
            CustomerId = model.CustomerId,
            CustomerCode = store?.Code,
            CustomerName = store?.Name,
            Applicant = model.Applicant,
            StorageRegion = model.StorageRegion,
            ApplicationReason = model.ApplicationReason,
            Package = model.Package,
            Engraving = model.Engraving,
            RequestDeliveryDate = model.RequestDeliveryDate,
            LaunchDate = model.LaunchDate,
            Remark = model.Remark,
            Status = model.Status,
            TotalQty = items.Sum(x => x.TotalQty),
            ItemCount = items.Count,
            Items = items,
        };
    }
}