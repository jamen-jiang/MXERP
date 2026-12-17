using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductRequisitions.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.EndProductRequisitions;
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
        return await _context.EndProductRequisitionSummary
            .Where(x => x.EndProductRequisition.Id == id)
            .ProjectToType<EndProductRequisitionDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductRequisitionDto>> GetPageAsync(
        GetPageEndProductRequisitionsQuery query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<EndProductRequisitionSummary> queryable = _context.EndProductRequisitionSummary
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.EndProductRequisition.Number.Contains(query.Number!))
            .WhereIf(query.CustomerId is > 0, x => x.EndProductRequisition.CustomerId == query.CustomerId!.Value)
            .WhereIf(!query.ApplicationDepartment.IsNullOrWhiteSpace(), x => x.EndProductRequisition.ApplicationDepartment.Contains(query.ApplicationDepartment!))
            .WhereIf(!query.StorageRegion.IsNullOrWhiteSpace(), x => x.EndProductRequisition.StorageRegion.Contains(query.StorageRegion!))
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.EndProductRequisition.Status == query.Status)
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.EndProductRequisition.Status != nameof(EndProductRequisitionStatusEnum.Canceled))
            .WhereIf(query.DeliveryTimeStart is not null, x => x.EndProductRequisition.DeliveryTime >= query.DeliveryTimeStart!.Value)
            .WhereIf(query.DeliveryTimeEnd is not null, x => x.EndProductRequisition.DeliveryTime <= query.DeliveryTimeEnd!.Value)
            .WhereIf(query.CreationTimeStart is not null, x => x.EndProductRequisition.CreationTime >= query.CreationTimeStart!.Value)
            .WhereIf(query.CreationTimeEnd is not null, x => x.EndProductRequisition.CreationTime <= query.CreationTimeEnd!.Value);

        long totalCount = await queryable.LongCountAsync(cancellationToken);
        List<EndProductRequisitionDto> items = await queryable
            .OrderByDescending(x => x.EndProductRequisition.CreationTime)
            .PageBy(query)
            .ProjectToType<EndProductRequisitionDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EndProductRequisitionDto>(totalCount, items);
    }
}
