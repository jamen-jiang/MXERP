using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductRequisitions.Queries;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.EndProductRequisitions;

/// <summary>
/// 成品备货申请查询服务
/// </summary>
[ScopedService]
public sealed class EndProductRequisitionQueryService : IEndProductRequisitionQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    public EndProductRequisitionQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<EndProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        EndProductRequisition? model = await _context.EndProductRequisition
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
        IQueryable<EndProductRequisition> queryable = _context.EndProductRequisition
            .WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!))
            .WhereIf(query.CustomerId is > 0, x => x.CustomerId == query.CustomerId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Applicant), x => x.Applicant.Contains(query.Applicant!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.ApplicationDepartment), x => x.ApplicationDepartment.Contains(query.ApplicationDepartment!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.StorageRegion), x => x.StorageRegion.Contains(query.StorageRegion!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(EndProductRequisitionStatusEnum.Canceled))
            .WhereIf(query.RequestDeliveryDateStart is not null, x => x.RequestDeliveryDate >= query.RequestDeliveryDateStart!.Value)
            .WhereIf(query.RequestDeliveryDateEnd is not null, x => x.RequestDeliveryDate <= query.RequestDeliveryDateEnd!.Value)
            .WhereIf(query.CreationTimeStart is not null, x => x.CreationTime >= query.CreationTimeStart!.Value)
            .WhereIf(query.CreationTimeEnd is not null, x => x.CreationTime <= query.CreationTimeEnd!.Value);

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

        return (await _context.Store.Where(x => storeIds.Contains(x.Id)).ToListAsync(cancellationToken)).ToDictionary(x => x.Id);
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