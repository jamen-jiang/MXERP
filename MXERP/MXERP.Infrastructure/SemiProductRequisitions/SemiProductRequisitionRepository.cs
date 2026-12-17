using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;
using Snow.Uow;

namespace MXERP.Infrastructure.SemiProductRequisitions;

/// <summary>
/// SemiProductRequisition仓储
/// </summary>
[ScopedService]
public class SemiProductRequisitionRepository : EfRepository<MXERPDbContext, SemiProductRequisition>, ISemiProductRequisitionRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    public SemiProductRequisitionRepository(IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SemiProductRequisition?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.SemiProductRequisitionItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsBySalesForecastIdAsync(long salesForecastId, long? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.SalesForecastId == salesForecastId && (excludeId == null || x.Id != excludeId), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SemiProductRequisition>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.ToList();
        if (idList.Count == 0)
        {
            return new List<SemiProductRequisition>();
        }

        return await (await GetQueryableAsync())
            .Include(x => x.SemiProductRequisitionItems)
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}
