using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SemiProductRequisitions.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.SemiProductRequisitions;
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
        return await _context.SemiProductRequisitionSummary
            .Where(x => x.SemiProductRequisition.Id == id)
            .ProjectToType<SemiProductRequisitionDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SemiProductRequisitionDto>> GetPageAsync(
        GetPageSemiProductRequisitionsQuery query,
        CancellationToken cancellationToken = default)
    {
        var queryable = _context.SemiProductRequisitionSummary
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.SemiProductRequisition.Number.Contains(query.Number!))
            .WhereIf(query.SalesForecastId is > 0, x => x.SemiProductRequisition.SalesForecastId == query.SalesForecastId.GetValueOrDefault())
            .WhereIf(query.CustomerId is > 0, x => x.SemiProductRequisition.CustomerId == query.CustomerId.GetValueOrDefault())
            .WhereIf(!query.Applicant.IsNullOrWhiteSpace(), x => x.SemiProductRequisition.Applicant.Contains(query.Applicant!))
            .WhereIf(query.ApplicationDepartmentId is > 0, x => x.SemiProductRequisition.ApplicationDepartmentId == query.ApplicationDepartmentId.GetValueOrDefault())
            .WhereIf(query.ApplicantId is > 0, x => x.SemiProductRequisition.ApplicantId == query.ApplicantId.GetValueOrDefault())
            .WhereIf(!query.StorageRegion.IsNullOrWhiteSpace(), x => x.SemiProductRequisition.StorageRegion.Contains(query.StorageRegion!))
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.SemiProductRequisition.Status == query.Status!)
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.SemiProductRequisition.Status != nameof(SemiProductRequisitionStatusEnum.Canceled))
            .WhereIf(!query.SalesForecastNumber.IsNullOrWhiteSpace(), x => x.SalesForecast != null && x.SalesForecast.Number.Contains(query.SalesForecastNumber!))
            .WhereIf(query.ApplicationTimeStart is not null, x => x.SemiProductRequisition.ApplicationTime >= query.ApplicationTimeStart.GetValueOrDefault())
            .WhereIf(query.ApplicationTimeEnd is not null, x => x.SemiProductRequisition.ApplicationTime <= query.ApplicationTimeEnd.GetValueOrDefault())
            .WhereIf(query.DeliveryTimeStart is not null, x => x.SemiProductRequisition.DeliveryTime >= query.DeliveryTimeStart.GetValueOrDefault())
            .WhereIf(query.DeliveryTimeEnd is not null, x => x.SemiProductRequisition.DeliveryTime <= query.DeliveryTimeEnd.GetValueOrDefault())
            .WhereIf(query.CreationTimeStart is not null, x => x.SemiProductRequisition.CreationTime >= query.CreationTimeStart.GetValueOrDefault())
            .WhereIf(query.CreationTimeEnd is not null, x => x.SemiProductRequisition.CreationTime <= query.CreationTimeEnd.GetValueOrDefault());

        long totalCount = await queryable.LongCountAsync(cancellationToken);
        List<SemiProductRequisitionDto> items = await queryable
            .OrderByDescending(x => x.SemiProductRequisition.CreationTime)
            .PageBy(query)
            .ProjectToType<SemiProductRequisitionDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SemiProductRequisitionDto>(totalCount, items);
    }
}
