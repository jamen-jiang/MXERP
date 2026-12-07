using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SalesForecasts;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;
using Snow.Uow;

namespace MXERP.Infrastructure.SalesForecasts;

/// <summary>
/// SalesForecast仓储
/// </summary>
[ScopedService]
public class SalesForecastRepository : EfRepository<MXERPDbContext, SalesForecast>, ISalesForecastRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    public SalesForecastRepository(IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SalesForecast?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.SalesForecastItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesForecast>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.ToList();
        if (idList.Count == 0)
        {
            return new List<SalesForecast>();
        }

        return await (await GetQueryableAsync())
            .Include(x => x.SalesForecastItems)
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}